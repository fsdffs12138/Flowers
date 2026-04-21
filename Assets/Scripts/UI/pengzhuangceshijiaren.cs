using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class pengzhuangceshijiaren : MonoBehaviour
{
    public GameObject machineFix;
    public GameObject jiaren;
    public GameObject hand;
    public GameObject ring;
    public Slider jiarenSlider;
    
    public GameObject[] gameObjects; // 你的5个 GameObject
    private int selectedObjectIndex = -1; // 初始化为无效索引
    public int zoneIndex;
    
    public float duration = 2f;
    private float currentTime = 0f;
    private float sliderValue = 0f;

    public bool isFixAcitve = false;
    private bool hasSelectedRandomObject = false;
    // Start is called before the first frame update
    void Start()
    {
        //Time.timeScale = 0.1f;
    }

    void OnEnable()
    {
        ring.SetActive(true);
    }
    // Update is called once per frame
    void Update()
    {
        if (machineFix.activeSelf && !jiaren.activeSelf)
        {
            jiaren.SetActive(true);
            //SelectRandomObject();
            jiarenSlider.value = sliderValue;
            currentTime = 0f;
            isFixAcitve = false;
        }

        if (machineFix.activeSelf && jiaren.activeSelf)
        {
            currentTime += Time.deltaTime;
            jiarenSlider.value = Mathf.Repeat(currentTime / duration, 1f);
            if (!hasSelectedRandomObject)
            {
                SelectRandomObject();
                hasSelectedRandomObject = true;
            }

            isFixAcitve = true;
        }

        rotationTell();
        fixMachineListen();
    }
    
    void SelectRandomObject()
    {
        if (gameObjects.Length > 0)
        {
            selectedObjectIndex = Random.Range(0, gameObjects.Length);
            Debug.Log($"Selected object index: {selectedObjectIndex}");
            // 设置所选对象为 Active
            gameObjects[selectedObjectIndex].SetActive(true);
        }
        else
        {
            Debug.LogWarning("No GameObjects found. Make sure to assign them in the Inspector.");
        }
    }

    void rotationTell()
    {
        if (hand.transform.rotation.z < 90 && hand.transform.rotation.z > 54)
            zoneIndex = 1;
        if (hand.transform.rotation.z < 54 && hand.transform.rotation.z > 18)
            zoneIndex = 2;
        if (hand.transform.rotation.z < 18 && hand.transform.rotation.z > -18)
            zoneIndex = 3;
        if (hand.transform.rotation.z < -18 && hand.transform.rotation.z > -54)
            zoneIndex = 4;
        if (hand.transform.rotation.z < -54 && hand.transform.rotation.z > -90)
            zoneIndex = 5;
    }

    void fixMachineListen()
    {
        if (jiaren.activeSelf)
        {
            rotationTell();
            if (Input.GetKeyDown(KeyCode.E))
            {
                switch (zoneIndex)
                {
                    case 1:
                        if (gameObjects[0].activeSelf)
                        {
                            gameObjects[0].SetActive(false);
                            ProgressBar.instance.fillImage.fillAmount += 0.4f;
                        }
                        else ring.SetActive(false);

                        break;
                    case 2:
                        if (gameObjects[1].activeSelf)
                        {
                            gameObjects[1].SetActive(false);
                            ProgressBar.instance.fillImage.fillAmount += 0.4f;
                        }
                        else ring.SetActive(false);

                        break;
                    case 3:
                        if (gameObjects[2].activeSelf)
                        {
                            gameObjects[2].SetActive(false);
                            ProgressBar.instance.fillImage.fillAmount += 0.4f;
                        }
                        else ring.SetActive(false);

                        break;
                    case 4:
                        if (gameObjects[3].activeSelf)
                        {
                            gameObjects[3].SetActive(false);
                            ProgressBar.instance.fillImage.fillAmount += 0.4f;
                        }
                        else ring.SetActive(false);

                        break;
                    case 5:
                        if (gameObjects[4].activeSelf)
                        {
                            gameObjects[4].SetActive(false);
                            ProgressBar.instance.fillImage.fillAmount += 0.4f;
                        }
                        else ring.SetActive(false);

                        break;
                }
            }
        }
    }
}
