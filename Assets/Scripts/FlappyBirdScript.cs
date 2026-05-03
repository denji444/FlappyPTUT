using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlappyBirdScript : MonoBehaviour
{
    public Rigidbody2D mrg;
    public float flapstrength;
    public LogicScript logic;
    public bool birdisalive = true;
    public AudioSource birdfly;
    
    [Header("Bird Skins")]
    public Sprite[] birdSkins; // Assign your bird sprites here in the Inspector!
    [Tooltip("Optional: specific scale for each bird skin. Element 0 matches Skin 0, etc.")]
    public Vector3[] birdScales; 

    // Start is called before the first frame update
    void Start()
    {
        birdfly=GetComponent<AudioSource>();
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

        // Debug check for missing skins
        if (birdSkins == null || birdSkins.Length == 0)
        {
             Debug.LogError("[BirdDebug] Bird Skins array is empty in FlappyBirdScript! The bird will be invisible. Please assign sprites in the Inspector.");
             return; // Exit early to avoid errors
        }

        // Load correct skin
        int selectedSkinIndex = PlayerPrefs.GetInt("SelectedBirdIndex", 0);
        
        Debug.Log($"[BirdDebug] Loaded SelectedBirdIndex: {selectedSkinIndex}. Total skins available: {birdSkins.Length}");

        if (selectedSkinIndex >= 0 && selectedSkinIndex < birdSkins.Length)
        {
            this.gameObject.GetComponent<SpriteRenderer>().sprite = birdSkins[selectedSkinIndex];
            
            // Apply custom scale if defined
            if (birdScales != null && selectedSkinIndex < birdScales.Length)
            {
                transform.localScale = birdScales[selectedSkinIndex];
            }
        }
        else
        {
            Debug.LogError($"[BirdDebug] Selected skin index {selectedSkinIndex} is out of bounds (0 to {birdSkins.Length - 1}). Defaulting to skin 0.");
            // Fallback to default
            this.gameObject.GetComponent<SpriteRenderer>().sprite = birdSkins[0];
             if (birdScales != null && birdScales.Length > 0)
            {
                transform.localScale = birdScales[0];
            }
        }
    }

    // Update is called once per frame
    //For Windows,MAC or Linux
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdisalive)
        {
            mrg.linearVelocity = Vector2.up * 6;
            birdfly.Play();
        }
        if (transform.position.y > 10 || transform.position.y < -8)
        {
            logic.G_over.Play();
            logic.gameover();
            birdisalive = false;
        }
    }
    //For Android
    /*void Update()
    {
        if (Input.touchCount > 0 && birdisalive)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                mrg.velocity = Vector2.up * 6;
            }
        }

        if (transform.position.y > 10 || transform.position.y < -8)
        {
            logic.gameover();
            birdisalive = false;
        }
    }*/
    public void OnCollisionEnter2D(Collision2D collision)
    {
        logic.G_over.Play();
        logic.gameover();
        birdisalive = false;
    }
}
