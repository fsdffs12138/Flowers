using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class endingControllor : MonoBehaviour
{
    
        public GameObject image1;
        public GameObject image2;
        public GameObject image3;

        private float interval = 1f;
        private float timer = 0f;
        private int currentIndex = 0;

        void Start()
        {
            // 初始化状态
            image1.SetActive(true);
            image2.SetActive(true);
            image3.SetActive(true);
        }

        void Update()
        {
            // 计时器递增
            timer += Time.deltaTime;

            // 到达切换间隔时切换状态
            if (timer >= interval)
            {
                //SwitchImages();
                timer = 0f; // 重置计时器
            }
        }

        void SwitchImages()
        {
            
            switch (currentIndex)
            {
                case 0:
                    //image1.SetActive(false);
                    image2.SetActive(true);
                    break;
                case 1:
                    //image2.SetActive(false);
                    image3.SetActive(true);
                    break;
                case 2:
                    //image3.SetActive(false);
                    image1.SetActive(true);
                    break;
            }

            // 更新索引
            currentIndex = (currentIndex + 1) % 3;
        }
    }
