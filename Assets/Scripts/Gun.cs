using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public Transform bulletImpact; // 총알 파편 효과 위치
    ParticleSystem bulletEffect;   // 총알 파편 파티클 시스템
    AudioSource bulletAudio;       // 총알 발사 사운드

    void Start()
    {
        // 총알 효과 파티클 시스템 컴포넌트 가져오기
        bulletEffect = bulletImpact.GetComponent<ParticleSystem>();
        // 총알 효과 오디오 소스 컴포넌트 가져오기
        bulletAudio = bulletImpact.GetComponent<AudioSource>();
    }
    
    //crosshair를 위한 속성
    public Transform crosshair;
    void Update()
    {
        //크로스 헤어 표시
        ARAVRInput.DrawCrosshair(crosshair);
        
        // 사용자가 IndexTrigger 버튼을 누르면
        if (ARAVRInput.GetDown(ARAVRInput.Button.IndexTrigger))
        {
            // 총알 오디오 재생
            bulletAudio.Stop();
            bulletAudio.Play();

            // Ray를 오른손 위치에서 방향으로 생성
            Ray ray = new Ray(ARAVRInput.RHandPosition, ARAVRInput.RHandDirection);
            RaycastHit hitInfo;

            // 플레이어와 타워 레이어 마스크 설정
            int playerLayer = 1 << LayerMask.NameToLayer("Player");
            int towerLayer = 1 << LayerMask.NameToLayer("Tower");
            int layerMask = playerLayer | towerLayer;

            // Raycast 실행
            if (Physics.Raycast(ray, out hitInfo, 200, ~layerMask))
            {
                // 총알 이펙트 재생
                bulletEffect.Stop();
                bulletEffect.Play();

                // 이펙트 위치 및 방향 설정
                bulletImpact.position = hitInfo.point;
                bulletImpact.forward = hitInfo.normal;
            }


        }
    }
}
