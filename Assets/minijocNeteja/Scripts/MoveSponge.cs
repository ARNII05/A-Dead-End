using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveSponge : MonoBehaviour
{
    Rigidbody2D sponge;
    public GameObject plate;
    public GameObject stain;
    GameObject clonePLate;
    GameObject cloneStain1; 
    GameObject cloneStain2; 
    GameObject cloneStain3;
    double positionX=0;
    double positionY=0;
    double sum = 0;
    double sum2 = 1;
    bool direction = true;
    bool direction2 = false;
    bool newPlate = true;
    bool moving = false;
    bool eliminatePlate=false;
    int contPlates = 0;

    void Start()
    {
        PlayerPrefs.SetInt("canSleep", 1);
        PlayerPrefs.SetInt("dishesTaskDone", 0);
        sponge = GetComponent<Rigidbody2D>();
        
        if (stain != null)
        {
            createPlate();
        }   
        
    }

    void Update()
    {
        if (contPlates <= 2)
        {
            if (!newPlate)
            {
                if (Input.GetKey(KeyCode.E))
                {
                    if (direction)
                    {
                        sum += 0.05;
                    }
                    else
                    {
                        sum -= 0.05;
                    }

                    if (direction2)
                    {
                        sum2 += 0.05;
                    }
                    else
                    {
                        sum2 -= 0.05;
                    }

                    if (sum >= 1.37 || sum <= -1.37)
                    {
                        direction = !direction;
                    }
                    if (sum2 >= 1 || sum2 <= -1)
                    {
                        direction2 = !direction2;
                    }

                    positionY = sum2;
                    positionX = sum;

                    sponge.MovePosition(new Vector3(clonePLate.transform.position.x + (float)positionX, clonePLate.transform.position.y + (float)positionY, clonePLate.transform.position.z));
                    Wait();
                }
                if (cloneStain1 == null && cloneStain2 == null && cloneStain3 == null)
                {
                    moveAndWait(5);
                    eliminatePlate = true;
                    newPlate = true;
                    moving = false;

                }
            }
            else
            {
                if (eliminatePlate)
                {
                    moveAndWait(5);

                    if (clonePLate.transform.position.x >= 5)
                    {
                        contPlates++;
                        eliminatePlate = false;

                    }
                }
                else
                {
                    if (!moving)
                    {
                        createPlate();
                        moving = true;
                        newPlate = true;
                    }
                    else
                    {
                        moveAndWait(0);
                        if (clonePLate.transform.position.x >= 0)
                        {
                            moving = false;
                            newPlate = false;
                        }
                    }
                }
            }
        }
        else
        {
            SceneManager.LoadScene("D1KitchenText2");
        }
    }

    public void createPlate()
    {
        PlayerPrefs.SetInt("dishesTaskDone", 0);
        if (clonePLate != null)
        {   
            Destroy(clonePLate);
        }

        clonePLate = Instantiate(plate, Vector2.zero, Quaternion.identity);
        clonePLate.transform.position = new Vector3(-5, 0, 0);

        createStains();

    }

    public void createStains()
    {
        double r = (UnityEngine.Random.Range(0, 240) / 100.0)-1.6;
        double r2 = (UnityEngine.Random.Range(0, 240) / 100.0) - 1.6;

        cloneStain1= Instantiate(stain, new Vector3(clonePLate.transform.position.x + (float)r, clonePLate.transform.position.y+(float)r2 + UnityEngine.Random.value, clonePLate.transform.position.z), Quaternion.identity);
        r = (UnityEngine.Random.Range(0, 240) / 100.0) - 1.6;
        r2 = (UnityEngine.Random.Range(0, 240) / 100.0) - 1.6;
        cloneStain2 = Instantiate(stain, new Vector3(clonePLate.transform.position.x + (float)r, clonePLate.transform.position.y + (float)r2 + UnityEngine.Random.value, clonePLate.transform.position.z), Quaternion.identity);
        r = (UnityEngine.Random.Range(0, 240) / 100.0) - 1.6;
        r2 = (UnityEngine.Random.Range(0, 240) / 100.0) - 1.6;
        cloneStain3 = Instantiate(stain, new Vector3(clonePLate.transform.position.x + (float)r, clonePLate.transform.position.y + (float)r2 + UnityEngine.Random.value, clonePLate.transform.position.z), Quaternion.identity);

        cloneStain1.transform.SetParent(clonePLate.transform);
        cloneStain2.transform.SetParent(clonePLate.transform);
        cloneStain3.transform.SetParent(clonePLate.transform);
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.2f);
    }

    void moveAndWait(float endPosition)
    {
         clonePLate.transform.position = new Vector3(clonePLate.transform.position.x + (float)0.2, clonePLate.transform.position.y, clonePLate.transform.position.z);
        
    }

}
