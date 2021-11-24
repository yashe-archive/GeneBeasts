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
            EventManager.SetupTeamSizeScreen += SetupTeamSize;
        }
        private void OnDisable()
        {
            EventManager.SetupTeamSizeScreen -= SetupTeamSize;
        }
        
        private void SetupTeamSize()
        {
            teamSizeScreen.SetActive(true);

            threePets.isOn = true;
            sixPets.isOn = false;
            ninePets.isOn = false;
        
            teamSizeContinue.onClick.RemoveAllListeners();
            teamSizeContinue.onClick.AddListener(delegate
            {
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
    
                teamSizeScreen.SetActive(false);
                EventManager.SetupAvailableCryptoPetsScreen?.Invoke(limit);
            });
        
            teamSizeBack.onClick.RemoveAllListeners();
            teamSizeBack.onClick.AddListener(delegate
            { 
                teamSizeScreen.SetActive(false);
                EventManager.SetupWalletScreen?.Invoke();
            });
        }
    }
}
