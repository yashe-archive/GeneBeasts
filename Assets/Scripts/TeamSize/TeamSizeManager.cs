using UnityEngine;
using UnityEngine.UI;

namespace TeamSize
{
    public class TeamSizeManager : MonoBehaviour
    {
        public GameObject teamSizeScreen;
        public Toggle threePets;
        public Toggle sixPets;
        public Toggle ninePets;
        public Button teamSizeContinue;
        public Button teamSizeBack;
    
        private void OnEnable()
        {
            //Delegate added to receive events
            EventManager.SetupTeamSizeScreen += SetupTeamSize;
        }
        private void OnDisable()
        {
            //Delegate removal
            EventManager.SetupTeamSizeScreen -= SetupTeamSize;
        }
        
        private void SetupTeamSize()
        {
            //Setup team size screen
            teamSizeScreen.SetActive(true);

            //Three number of pets is default, these are toggle buttons
            threePets.isOn = true;
            sixPets.isOn = false;
            ninePets.isOn = false;
        
            //Clearing residual event listeners if any
            teamSizeContinue.onClick.RemoveAllListeners();
            teamSizeContinue.onClick.AddListener(delegate
            {
                //Navigate to Available crypto pets screen if continue button is pressed
                
                // Check which toggle is on when the user clicks continue button
                //Three toggle is default selected
                var limit = 3;
                if (threePets.isOn)
                {
                    limit = 3;
                }
                else if (sixPets.isOn)
                {
                    limit = 6;
                }
                else if (ninePets.isOn)
                {
                    limit = 9;
                }

                //Turn off team size screen
                teamSizeScreen.SetActive(false);
                
                //Invoke event to setup Available Crypto Pets screen with selected limit as parameter
                EventManager.SetupAvailableCryptoPetsScreen?.Invoke(limit);
            });
        
            //Clearing residual event listeners if any
            teamSizeBack.onClick.RemoveAllListeners();
            teamSizeBack.onClick.AddListener(delegate
            { 
                //Navigate back to wallet screen if back button is pressed
                
                //Turn off team size screen
                teamSizeScreen.SetActive(false);
                
                //Invoke event to setup wallet screen
                EventManager.SetupWalletScreen?.Invoke();
            });
        }
    }
}
