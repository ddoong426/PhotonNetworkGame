using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class PlayerController : MonoBehaviourPunCallbacks
{
    [Header("Move")]
    [SerializeField] private float moveSpeed = 5f; // 플레이어 이동 속도
    private Vector3 MoveDir;                       // 플레이어의 이동 방향
    private Vector3 moveMent;                      // 이동 변수에 의한 결과
    private Rigidbody rigidbody;

    [Header("View")]
    public Transform viewPoint;                    // View Point를 통해서 캐릭터의 상하 회전을 구현
    public float mouseSensitivy = 1f;              // 마우스의 회전 속도 제어 값
    public float verticalRotation;                 // 회전 변경 사항 저장 변수
    private Vector2 mouseInput;                    // Mouse의 Input값을 저장하는 변수
    public bool inverseMouse;                      // 마우스를 위로 움직일 때 아래로 회전할지, 위로 회전할지 결정하는 변수
    public Camera cam;                             // Player 본인이 소유한 카메라

    [Header("Jump")]
    public KeyCode JumpKeyCode = KeyCode.Space;
    [SerializeField] private float jumpPower = 5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 5f;
    public bool isGrounded;
    private float yVel;

    [Header("Photon Components")]
    PhotonView PV;                                 // PV객체를 이용하여 인스턴스된 오브젝트의 소유권 확인
    public GameObject HiddenObject;                // 1인칭 시점에서 숨기고 싶은 오브젝트

    private void Awake()
    {
        InitializeComponents();
        PhotonSetup();
    }

    private void InitializeComponents()
    {
        PV = GetComponent<PhotonView>();
        rigidbody = GetComponent<Rigidbody>();
    }

    private void PhotonSetup()
    {
        if (!photonView.IsMine) // 내 플레이어가 아니면 카메라를 비활성화
        {
            cam.gameObject.SetActive(false);
            if (HiddenObject != null)
                HiddenObject.layer = 0;
        }
    }

    private void Start()
    {
        InitializeAttackInfo();
    }

    // 컴퓨터마다 프레임을 생성하는 성능이 다르기 때문에 Time.deltaTime으로 컴퓨터간의 같은 시간에 같은 횟수를 보장
    void Update()
    {
        if (photonView.IsMine)
        {
            CheckCollider();

            // 플레이어 인풋
            HandleInput();
            HandleView();

            PlayerAttack();
        }
    }

    private void FixedUpdate()
    {
        // Rigidbody AddForce(관성의 힘을 제어해주는 함수) - moveSpeed 만큼만 움직임
        Move();
        LimitSpeed();
    }

    private void HandleInput()
    {
        // 캐릭터 이동 방향
        float Horizontal = Input.GetAxisRaw("Horizontal");
        float Vertical = Input.GetAxisRaw("Vertical");

        MoveDir = new Vector3(Horizontal, 0, Vertical);

        // 캐릭터 회전
        mouseInput = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * mouseSensitivy;
        moveMent = (transform.forward * MoveDir.z) + (transform.right * MoveDir.x).normalized;

        // 캐릭터 점프
        ButtonJump();
    }

    private void HandleView()
    {
        // 캐릭터의 좌우 회전
        transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y + mouseInput.x, transform.eulerAngles.z);
        // 캐릭터의 상하 회전
        verticalRotation += mouseInput.y;
        verticalRotation = Mathf.Clamp(verticalRotation, -60f, 60f);

        if (inverseMouse)
            viewPoint.rotation = Quaternion.Euler(verticalRotation, transform.eulerAngles.y, transform.eulerAngles.z);
        else
            viewPoint.rotation = Quaternion.Euler(-verticalRotation, transform.eulerAngles.y, transform.eulerAngles.z);
    }

    private void LimitSpeed()
    {
        // Rigidbody.Velocity : 현재 Rigidbody 객체의 속도
        // Rigidbody.velocity 현재 캐릭터의 속도, 방향을 즉시 변경시킨다. 비현실적인 움직임으로 보일 수 있다.
        Vector3 currentSpeed = new Vector3(rigidbody.velocity.x, 0, rigidbody.velocity.z);

        if (currentSpeed.magnitude > moveSpeed)
        {
            Vector3 limitSpeed = currentSpeed.normalized * moveSpeed;
            rigidbody.velocity = new Vector3(limitSpeed.x, rigidbody.velocity.y, limitSpeed.z);
        }
    }

    private void Move()
    {
        rigidbody.AddForce(moveMent * moveSpeed, ForceMode.Impulse);
    }

    private void ButtonJump()
    {
        // 조건문 : 키 입력 + 현재 상태 땅인지 아닌지
        if (Input.GetKey(JumpKeyCode) && isGrounded)
            Jump();
    }

    private void Jump()
    {
        rigidbody.velocity = new Vector3(rigidbody.velocity.x, 0, rigidbody.velocity.z);

        rigidbody.AddForce(transform.up * jumpPower, ForceMode.Impulse);
    }

    private void CheckCollider()
    {
        // Physics
        isGrounded = Physics.Raycast(transform.position, -transform.up, groundCheckDistance, groundLayer);
    }


    #region Player Attack
    public GameObject bulletImpact; // 플레이어의 공격의 피격 효과 인스턴스
    public float bulletAliveTime = 2f;
    public float shootDistance = 10f;
    public float fireCoolTime = 0.1f;
    private float fireCounter;
    public bool isAutomatic;    // True일 때 연사 공격 가능. false일 때 단일 클릭으로 공격 가능

    public Gun[] allGuns;
    private int currentGunIndex = 0;
    private MuzzleFlash currentMuzzle;

    private void PlayerAttack()
    {
        CoolDownFunction();
        SelectGun();
        InputAttack();
    }

    private void CoolDownFunction()
    {
        fireCounter -= Time.deltaTime;
    }

    private void SelectGun()    // 마우스 휠 버튼으로 1 ~ N 까지 등록된 무기를 변경 기능
    {
        if (Input.GetAxisRaw("Mouse ScrollWheel") > 0)
        {
            currentGunIndex++;

            // 예외 사항
            // 배열의 크기보다 큰 경우
            if (currentGunIndex >= allGuns.Length)
            {
                currentGunIndex = 0;
            }

            SwitchGun();
        }
        else if (Input.GetAxisRaw("Mouse ScrollWheel") < 0)
        {
            currentGunIndex--;

            // 예외 사항
            if(currentGunIndex < 0)
            {
                currentGunIndex = allGuns.Length - 1;
            }

            SwitchGun();
        }
    }

    private void InputAttack()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (fireCounter <= 0)
                Shoot();
        }
    }

    private void InitializeAttackInfo()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        fireCounter = fireCoolTime;
        currentGunIndex = 0;
        SwitchGun();
    }

    // 들여 쓰기를 ctrl + K + D
    private void Shoot()
    {
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, shootDistance))
        {
            // Raycast가 hit한 지점에 object가 생성된다.
            GameObject bulletObject = Instantiate(bulletImpact, hit.point + (hit.normal * 0.002f), Quaternion.LookRotation(hit.normal, Vector3.up));

            // 공격할 때 Muzzle Effect 발생
            currentMuzzle.gameObject.SetActive(true);
            // 일정 시간 후에 인스턴스한 오브젝트를 파괴한다.
            Destroy(bulletObject, bulletAliveTime);
        }

        // 사격이 끝날 때, 사격 쿨타임을 리셋
        fireCounter = fireCoolTime;
    }

    private void SwitchGun()
    {
        // AllGuns 안에 있는 모든 오브젝트 비활성화.
        foreach(var gun in allGuns)
        {
            gun.gameObject.SetActive(false);
        }
        // AllGuns[currentGunIndex] 해당하는 오브젝트 활성화.
        allGuns[currentGunIndex].gameObject.SetActive(true);
        // Gun을 매개 변수로 사용하는 Gun 정보 동기화 함수
        SetGunAttribute(allGuns[currentGunIndex]);
    }

    private void SetGunAttribute(Gun gun)   // Data = Class (Class - Data) 파싱
    {
        fireCoolTime = gun.fireCoolTime;
        isAutomatic = gun.isAutomatic;
        currentMuzzle = gun.MuzzleFlash.GetComponent<MuzzleFlash>();
    }
    #endregion

    private void OnDrawGizmos()
    {
        // 땅과 충돌을 하는지 보기 위한 Gizmo 함수
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + (-transform.up * groundCheckDistance));
        // 에디터 실행해서. DrawLine 땅에 닿는 길이를 설정    

        // 플레이어의 사격 범위를 파악하기 위한 Gizmo 함수
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(cam.transform.position, cam.transform.forward * shootDistance);
    }
}
