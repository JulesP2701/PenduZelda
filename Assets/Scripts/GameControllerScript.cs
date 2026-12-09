using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
public class GameControllerScript : MonoBehaviour
{

 
[SerializeField] private TextMeshProUGUI attempt_left;
	[SerializeField] private TextMeshProUGUI hidden_word;
	[SerializeField] private TextMeshProUGUI usedLetters;
	[SerializeField] private TMP_InputField letter_input;
	[SerializeField] private Button submitButton;

	[SerializeField] private string attempts_left_text = "Tentatives restantes : ";
	private const string WordtoFind = "EXEMPLE";
	private char[] _guessingWord;
	private const char HidingCharacter = '_';
	private int _attemptsLeftCount;
	private string _usedLettersList;
	private string _attemptsLeftLabel = "Tentatives restantes : ";
	private const int MaxErrors = 6;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
    initializeGame();  
	checkLetterInput();
	}
    // Update is called once per frame
    void Update()
    {

    }


	private void initializeGame()
    {
	_guessingWord = new string (HidingCharacter, WordtoFind.Length).ToCharArray();
	hidden_word.text = new string(_guessingWord);


		_usedLettersList = "";
		usedLetters.text = _usedLettersList;

		_attemptsLeftCount = MaxErrors;
		
		attempts_left_text =  _attemptsLeftLabel + _attemptsLeftCount;
		emptyletterInput();	
	}
   private void emptyletterInput()
    {
        letter_input.text = "";
		letter_input.ActivateInputField();
		letter_input.interactable = true;
	}
    public void checkLetterInput()
 	{
		// Handle letter input checking logic here
	}
    private void ValidateInput()
	{
		// Handle input validation logic here
	}
    private void CheckGameOver()
	{
		// Handle game over checking logic here
	}
}
