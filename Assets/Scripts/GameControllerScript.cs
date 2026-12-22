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

	private int _wordLength;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
    initializeGame();  
	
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
		
		attempt_left.text =  _attemptsLeftLabel + _attemptsLeftCount;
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
		string input = letter_input.text.Trim().ToUpper();

		emptyletterInput();
		char letter = input[0];
		if(_usedLettersList != "")
		{
			_usedLettersList += ",";
		}
		_usedLettersList += letter;
		usedLetters.text = _usedLettersList;

		bool letterisFound = false;
		for(int i = 0; i < WordtoFind.Length; i++)
		{
			if (WordtoFind[i] == letter)
			{
				_guessingWord[i] = letter;
				letterisFound = true;
			}
		}
		if (letterisFound)
		{
			hidden_word.text = new string(_guessingWord);
		}
		else
		{
			_attemptsLeftCount--;
			attempts_left_text = _attemptsLeftLabel + _attemptsLeftCount.ToString();
		}
		if(!ValidateInput())
		{
			return;
		}

	}
    private bool ValidateInput(string Inputstring)
	{
	if(string.IsNullOrEmpty(Inputstring) || Inputstring.Length != 1)

	{
		Debug.LogWarning("Entrée invalide. Veuillez entrer une seule lettre.");
			return false;
	}
	return true;
		if (!char.IsLetter(Inputstring[0]))
		{
			Debug.LogWarning("Entrée invalide. Veuillez entrer une lettre.");
			return false;
		}
		if(_usedLettersList.Contains(Inputstring[0].ToString()))
		{
			Debug.LogWarning("Lettre déjà utilisée. Veuillez entrer une nouvelle lettre.");
			return false;
		}
	}
    private void CheckGameOver()
	{
		if(_attemptsLeftCount <= 0)
		{
		hidden_word.text = WordtoFind;
		letter_input.interactable = false;
			letter_input.DeactivateInputField();
			submitButton.interactable = false;
			attempt_left.color = Color.red;
		}
		else if (System.Array.IndexOf(_guessingWord, HidingCharacter) == -1)
		{
			hidden_word.text = WordtoFind;
			letter_input.interactable = false;
			submitButton.interactable = false;
		}
	}
}
