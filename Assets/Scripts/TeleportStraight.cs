using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportStraight : MonoBehaviour
{
    //텔레포트 표시할 UI
    public Transform TeleportCircleUI;
    //선을 그릴 라인 렌더러
    LineRenderer lr;
    //최초 텔레포트 UI의 크기
    Vector3 originScale= Vector3.one * 0.02f;
    //워프 사용 여부
    public bool isWarp = false;
    //워프에 걸리는 시간
    public float warpTime=0.1f;

    void Start()
    {
        //시작할 때 비활성화 한다.
        TeleportCircleUI.gameObject.SetActive(false);
        //라인 렌더러 컴포넌트 얻어오기
        lr = GetComponent<LineRenderer>();
    }

    void Update()
    {
        //왼쪽 컨트롤러의 [One]버튼을 누르면
        if(ARAVRInput.GetDown(ARAVRInput.Button.HandTrigger,ARAVRInput.Controller.RTouch))
        {
            //라인 렌더러 컴포넌트 비활성화
            lr.enabled=true;
        }
        
        //왼쪽 컨트롤러의 [One]버튼에서 손을 떼면
        else if (ARAVRInput.GetUp(ARAVRInput.Button.HandTrigger,ARAVRInput.Controller.RTouch))
        {
            //라인 렌더러 비활성화
            //lr.enabled=false;
            //텔레포트 UI비활성화
            if (TeleportCircleUI.gameObject.activeSelf)
            {
                GetComponent<CharacterController>().enabled=false;
                //텔레포트 UI위치로 순간 이동
                transform.position=TeleportCircleUI.position+Vector3.up;
                GetComponent<CharacterController>().enabled=true;
            }
            //텔레포트 UI비활성화
            TeleportCircleUI.gameObject.SetActive(false);
            
        }
        
        //왼쪽 컨트롤러의 [One]버튼을 누르고 있을 때
        else if (ARAVRInput.Get(ARAVRInput.Button.HandTrigger, ARAVRInput.Controller.RTouch))
        {
            //1.왼쪽 컨트롤러를 기준으로 Ray를 만든다
            Ray ray= new Ray(ARAVRInput.RHandPosition, ARAVRInput.RHandDirection);
            RaycastHit hitInfo;
            int layer = 1 << LayerMask.NameToLayer("Terrain");
            //2.Terrain만 Ray충돌 검출
            if (Physics.Raycast(ray,out hitInfo, 200, layer))
            {
                //3.Ray가 부딪힌 지점에 라인 그리기
                lr.SetPosition(0,ray.origin);
                lr.SetPosition(1,hitInfo.point);
                //4.Ray가 부딪힌 지점에 텔레포트 UI표시
                TeleportCircleUI.gameObject.SetActive(true);
                TeleportCircleUI.position=hitInfo.point;
                //텔레포트 UI가 위로 누워 있도록 방향 설정
                TeleportCircleUI.forward=hitInfo.normal;
                //텔레포트 UI의 크기가 거리에 따라 보정되도록 설정
                TeleportCircleUI.localScale=originScale*Mathf.Max(1,hitInfo.distance);
            }
            else
            {
                //Ray 충돌이 발생하지 않으면 선이 Ray방향으로 그려지도록 처리
                lr.SetPosition(0,ray.origin);
                lr.SetPosition(1,ray.origin+ARAVRInput.RHandPosition*200);
                //텔레포트 UI는 화면에서 비활성화
                TeleportCircleUI.gameObject.SetActive(false);
            }
        }
    }
}
