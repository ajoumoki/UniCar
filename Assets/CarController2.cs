using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController2 : MonoBehaviour
{
    public GameObject CarPrefab; //GameObject형 CarPrefab 불러오기
    float delta = 0; //delta값을 0으로 지정
    public Sprite RacingCar03; //스프라이트 RacingCar03 연결
    public Sprite RacingCar04; //스프라이트 RacingCar04 연결
    public Sprite RacingCar05; //스프라이트 RacingCar05 연결
    public Sprite RacingCar06; //스프라이트 RacingCar06 연결
    public Sprite RacingCar07; //스프라이트 RacingCar07 연결
    public Sprite RacingCar08; //스프라이트 RacingCar08 연결
    public Sprite RacingCar09; //스프라이트 RacingCar09 연결
    public Sprite RacingCar10; //스프라이트 RacingCar10 연결
    public Sprite RacingCar11; //스프라이트 RacingCar11 연결
    public Sprite RacingCar12; //스프라이트 RacingCar12 연결
    public Sprite RacingCar13; //스프라이트 RacingCar13 연결
    public Sprite RacingCar14; //스프라이트 RacingCar14 연결
    public Sprite RacingCar15; //스프라이트 RacingCar15 연결
    public Sprite RacingCar16; //스프라이트 RacingCar16 연결
    public Sprite RacingCar17; //스프라이트 RacingCar17 연결
    public Sprite RacingCar18; //스프라이트 RacingCar18 연결
    public Sprite RacingCar19; //스프라이트 RacingCar19 연결
    public Sprite RacingCar20; //스프라이트 RacingCar20 연결
    int random; //int형 필드 random
    int score = 0; //int형 필드 score를 0으로 지정
    // Start is called before the first frame update
    void Start()
    {
 
    }

    // Update is called once per frame
    void Update()
    {
        this.delta += Time.deltaTime; //delta에 프레임 시간을 더하기
        if (this.delta > level.CarSpan) //만약 delta값이 level코드의 CarSpan값보다 크면
        {
            this.delta = 0; //delta값 초기화하기
            GameObject go = Instantiate(CarPrefab); // CarPrefab을 복제하여 새로운 게임 오브젝트를 생성하고 go 변수에 저장

            int random = Random.Range(3, 21); //random 변수에 3에서 20중 랜덤한 값 저장
            if (random == 3) //만약 random값이 3이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar03; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar03 스프라이트를 적용한다.
            }
            else if (random == 4) //만약 random값이 4이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar04; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar04 스프라이트를 적용한다.
            }
            else if (random == 5) //만약 random값이 5이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar05; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar05 스프라이트를 적용한다.
            }
            else if (random == 6) //만약 random값이 6이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar06; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar06 스프라이트를 적용한다.
            }
            else if (random == 7) //만약 random값이 7이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar07; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar07 스프라이트를 적용한다.
            }
            else if (random == 8) //만약 random값이 8이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar08; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar08 스프라이트를 적용한다.
            }
            else if (random == 9) //만약 random값이 9이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar09; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar09 스프라이트를 적용한다.
            }
            else if (random == 10) //만약 random값이 10이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar10; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar10 스프라이트를 적용한다.
            }
            else if (random == 11) //만약 random값이 11이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar11; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar11 스프라이트를 적용한다.
            }
            else if (random == 12) //만약 random값이 12이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar12; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar12 스프라이트를 적용한다.
            }
            else if (random == 13) //만약 random값이 13이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar13; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar13 스프라이트를 적용한다.
            }
            else if (random == 14) //만약 random값이 14이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar14; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar14 스프라이트를 적용한다.
            }
            else if (random == 15) //만약 random값이 15이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar15; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar15 스프라이트를 적용한다.
            }
            else if (random == 16) //만약 random값이 16이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar16; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar16 스프라이트를 적용한다.
            } 
            else if (random == 17) //만약 random값이 17이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar17; // CarPrefab의 SpriteRenderer 컴포넌트에 RacingCar17 스프라이트를 적용한다.
            }
            else if (random == 18) //만약 random값이 18이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar18;
            }
            else if (random == 19) //만약 random값이 19이면
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar19;
            }
            else if (random == 20)
            {
                CarPrefab.GetComponent<SpriteRenderer>().sprite = RacingCar20;
            }
            float px = Random.Range(-2.85f, 2.86f);
            go.transform.position = new Vector3(px, 5, 0);
        }
    }
}
