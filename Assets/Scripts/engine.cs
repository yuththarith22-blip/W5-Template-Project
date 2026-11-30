using UnityEngine;
using UnityEngine.UI;
using TMPro;

// =====================================================================
//  ROCK - PAPER - SCISSORS  |  Lab Exercise
// =====================================================================
//  Worksheet scene setup (the saved scene uses TMP and different names):
//  [ ] Images: ImgYou, ImgCom      Texts (Legacy): TxtYou, TxtCom, TxtResult
//  [ ] Buttons: 1_Rock, 2_Paper, 3_Scissors
//  [ ] Assets/Resources/: img_1 (rock), img_2 (paper), img_3 (scissors) as Sprites
//  [ ] Each button OnClick -> GameManager.OnButtonClick -> drag the button itself in
//
//  Number code:  1 = Rock   2 = Paper   3 = Scissors
// =====================================================================

public class engine : MonoBehaviour
{
    // STEP 1 - Variables
    Image imgYou;
    Image imgCom;
    TMP_Text txtYou;
    TMP_Text txtCom;
    TMP_Text txtResult;
    int cntYou;
    int cntCom;

    public int winScore = 3;          // points needed to win
    public GameObject endPanel;       // panel with final text + Restart button
    public TMP_Text txtFinal;         // "YOU WIN" / "YOU LOSE" text
    public Button btnRestart;         // your existing restart button
    bool gameOver;


    // STEP 2 - Find UI objects
    // Find the saved scene objects and set the opening message.
    // HINT: imgYou = GameObject.Find("ImgYou").GetComponent<Image>();
    private void InitGame()
    {
        imgYou = GameObject.Find("ImgYou").GetComponent<Image>();
        Transform panel = imgYou.transform.parent;
        txtCom = panel.Find("imgScore/Text").GetComponent<TMP_Text>();
        txtResult = panel.Find("TxtResult").GetComponent<TMP_Text>();

        foreach (Transform child in panel)
        {
            if (child.name != "imgCam") continue;

            Transform score = child.Find("Text");
            if (score == null)
                imgCom = child.GetComponent<Image>();
            else
                txtYou = score.GetComponent<TMP_Text>();
        }

        SetResult(4, 4);
        txtResult.text = "Select the button below";

        foreach (Button button in panel.parent.GetComponentsInChildren<Button>())
        {
            if (GetChoice(button.name) == 0) continue;

            GameObject choice = button.gameObject;
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(() => OnButtonClick(choice));
        }

        endPanel.SetActive(false);
        btnRestart.onClick.RemoveAllListeners();
        btnRestart.onClick.AddListener(RestartGame);
    }


    // STEP 3 - Start the game
    // Start the game only on the GameManager object.
    // HINT: Start() runs once, before the first frame.
    void Start()
    {
        if (gameObject.name != "GameManager")
        {
            enabled = false;
            return;
        }

        InitGame();
    }

    public void OnButtonClick(GameObject buttonObject)
    {
        if (gameOver) return;   // <-- add this line
        Debug.Log(buttonObject.name + " clicked.");
        int you = GetChoice(buttonObject.name);
        if (you != 0)
            CheckResult(you);
    }


    // STEP 4 - Quit with Escape
    // Quit the built game when Escape is pressed.
    // HINT: Input.GetKeyDown(KeyCode.Escape) and Application.Quit()
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
    }


    // STEP 5 - Read the clicked button
    // Read the first character or use the saved scene button name.
    // HINT: int.Parse(buttonObject.name.Substring(0, 1))
    //
    // EXPLAIN:
    //   All 3 buttons call this SAME function. Each button sends ITSELF
    //   (the object you dragged into the OnClick slot), so we use its NAME
    //   to know which one was clicked.
    //
    //   Example: player clicks the "2_Paper" button
    //     buttonObject.name          -> "2_Paper"   (string)
    //     .Substring(0, 1)           -> "2"         (1 character, starting at position 0)
    //     int.Parse("2")             -> 2           (now a number we can calculate with)
    //     CheckResult(2)             -> send it to Step 6
    //


    int GetChoice(string buttonName)
    {
        if (buttonName.StartsWith("1") || buttonName == "rock") return 1;
        if (buttonName.StartsWith("2") || buttonName == "paper") return 2;
        if (buttonName.StartsWith("3") || buttonName == "scissor btn") return 3;
        return 0;
    }


    // STEP 6 - Decide who wins
    // Pick the computer choice and update the result and scores.
    // HINT: Random.Range(1, 4); try k = yourResult - comResult -> you win when k is 1 or -2.
    //
    // EXPLAIN:
    //   a) Computer picks a number
    //      Random.Range(1, 4) with int numbers does NOT include the max,
    //      so it gives 1, 2 or 3. (Random.Range(1, 3) would never pick Scissors!)
    //
    //   b) Find the winner with one subtraction: k = yourResult - comResult
    //
    //        You          Com          k      Result
    //        2 Paper      1 Rock       1      You win
    //        3 Scissors   2 Paper      1      You win
    //        1 Rock       3 Scissors  -2      You win
    //        same         same         0      Draw
    //        anything else          -1 or 2   Computer wins
    //
    //      Each number beats the one just below it, and Rock (1) wraps
    //      around to beat Scissors (3). So:
    //        if k == 0               -> Draw
    //        else if k == 1 or -2    -> You win     (add 1 to your counter)
    //        else                    -> Computer win (add 1 to computer counter)
    //
    //   c) Put the message in the result Text, e.g. txtResult.text = "You win.";
    //
    //   d) Finally call SetResult(yourResult, comResult) to send BOTH numbers to Step 7.
    void CheckResult(int yourResult)
    {
        int comResult = Random.Range(1, 4);
        int k = yourResult - comResult;
        if (k == 0)
        {
            txtResult.text = "Draw.";
        }
        else if (k == 1 || k == -2)
        {
            txtResult.text = "You win.";
            cntYou++;
        }
        else
        {
            txtResult.text = "Computer wins.";
            cntCom++;
        }

        SetResult(yourResult, comResult);
        CheckGameOver();
    }


    // STEP 7 - Update the UI
    // Load both sprites, flip the computer image, and show both scores.
    // HINT: Resources.Load("img_" + you, typeof(Sprite)) as Sprite;  localScale = new Vector3(-1, 1, 1);  .ToString()
    //
    // EXPLAIN:
    //   a) Change the pictures
    //      "img_" + you              -> "img_2"  (file name, no .png)
    //      Resources.Load(...)       -> looks ONLY inside the Assets/Resources folder
    //      typeof(Sprite) / as Sprite -> load it as a Sprite (the type an Image can show)
    //      imgYou.sprite = ...       -> put that picture on the Image
    //      Do the same for imgCom with the "com" number.
    //      Picture blank? -> file not in Resources, or Texture Type is not "Sprite (2D and UI)".
    //
    //   b) Flip the computer's hand
    //      imgCom.transform.localScale = new Vector3(-1, 1, 1);
    //      x = -1 mirrors the image left <-> right, so both hands face each other.
    //      (We reuse the same 3 pictures for both sides.)
    //
    //   c) Show the scores
    //      .text only accepts a string, but our counters are int,
    //      so convert first: txtYou.text = cntYou.ToString();  (same for computer)
    void SetResult(int you, int com)
    {
        imgYou.sprite = Resources.Load<Sprite>("img_" + you);
        imgCom.sprite = Resources.Load<Sprite>("img_" + com);
        imgCom.transform.localScale = new Vector3(-1, 1, 1);
        txtYou.text = cntYou.ToString();
        txtCom.text = cntCom.ToString();
    }

    void CheckGameOver()
    {
        if (cntYou >= winScore)
            EndGame("YOU WIN THE GAME!");
        else if (cntCom >= winScore)
            EndGame("YOU LOSE!");
    }

    void EndGame(string message)
    {
        gameOver = true;
        txtFinal.text = message;
        endPanel.SetActive(true);
    }

    public void RestartGame()
    {
        cntYou = 0;
        cntCom = 0;
        gameOver = false;
        endPanel.SetActive(false);
        SetResult(4, 4);
        txtResult.text = "Select the button below";
    }


    // STEP 8 - Test
    // TODO: Play 20 rounds and check images, result text, and scores are all correct.
    // HINT: A Draw should not change either score.
}
