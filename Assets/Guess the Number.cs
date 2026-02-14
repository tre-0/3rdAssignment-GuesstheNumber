using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GuesstheNumber : MonoBehaviour
{
    int randomNumber;
    //initializes the random number as a variable
    int playerNumber;
    //initializes the player's guess as a variable
    int tries = 3;
    //The amount of tries the player has to guess the number

    [SerializeField] TMP_InputField inputFieldUser;
    //initializes the input field for the player's guess
    [SerializeField] TextMeshProUGUI textResult;
    //initializes the text field for the result of the player's guess
    [SerializeField] Button submitButton;
    //initializes the submit button for the player's guess

    //NOTE:
    /*
        THIS IS IMPORTANT: SerializeField is initialized to allow the input field, text result, and submit button
        to be assigned in the Unity Editor.
        This allows the script to reference these UI elements in order for changes to appear.
    */
    void Start()
    {
        GameSetup();
        //A function to start the game properly (MAIN program starts here)
    }

    void GameSetup()
    {
        randomNumber = Random.Range(1, 100);
        playerNumber = 0;
        tries = 3;
        //Initializes the random number (between 1 and 100), the player's guess, and the amount of tries.

        Debug.Log("The Random Number is: " + randomNumber);
        //For testing purposes to see if the random number is initialized properly. 
        //You can cheat by looking at the console.

        
        if (textResult != null)
        //Checks if the textResult variable is assigned in the Unity Editor to avoid null reference errors.
        {
            textResult.text = "Guess a number between 1-100! You have " + tries + " tries.";
        }
    }

    public void submitGuess()
    //Function to submit a player's guess to check if it's correct through a butotn
    {

        if (int.TryParse(inputFieldUser.text, out playerNumber))
        {
            //Checks if player's input is a valid integer

            if (playerNumber < randomNumber)
            {
                tries--;
                textResult.text = "Too low! Try again. You have " + tries + " tries left.";;
            }
            //Checks if player's guess is too low, and updates the result text and tries accordingly.
            else if (playerNumber > randomNumber)
            {   
                tries--;
                textResult.text = "Too high! Try again. You have " + tries + " tries left.";
            }
            //Checks if player's guess is too high, and updates the result text and tries accordingly.
            else
            {
                textResult.text = "Congratulations! You've guessed the number!";
                if (inputFieldUser != null)
                {
                    inputFieldUser.interactable = false; 
                    submitButton.interactable = false;
                }
                //Checks if player's guess is correct, and updates result text while disabling input and submit button
            }
        }
        else
        {   
            tries--;
            textResult.text = "Please enter a valid number. You have " + tries + " tries left.";
        }
        //Checks if player's input is not a valid integer, updates tries and text result accoridingly

        inputFieldUser.text = "";
        //clears input field to allow a new guess.
        //NOTE: This is placed outside of the if-else statements to ensure that the input field is cleared regardless
        //if the answer is right or wrong

        if (tries == 0)
        {
            textResult.text = "Game Over! The correct number was: " + randomNumber;

        }
        //Checks if the player has no more tries, and updates the result to show the correct number
         if (tries < 0)
        {
            textResult.text = "Please stop guessing, you already failed.";
            inputFieldUser.interactable = false; 
            submitButton.interactable = false;
        }
        //Checks if the player already failed, and removes the ability to guess again.
    }

    public void ResetGame()
    //Function that resets the game through the reset button
    {
        randomNumber = Random.Range(1, 100);
        tries = 3;
        textResult.text = "Guess a number between 1-100! You have " + tries + " tries.";
        inputFieldUser.text = "";
        inputFieldUser.interactable = true;
        submitButton.interactable = true;
        Debug.Log("The new Random Number is: " + randomNumber);
    }
    //Resets the random number, tries, input field, and result text.
    //Allows the ability to click the submit button and input numbers again.
}