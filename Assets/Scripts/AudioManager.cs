using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public Animator animator;

    public Button muteSwitch;
    public GameObject muteImage;

    public Button volumeControl;

    public Slider volumeLevel;

    public AudioSource audioSource;
    
    // Start is called before the first frame update
    private static AudioManager _audioManagerInstance;  
 
    //Awake is always called before any Start functions
    private void Awake()
    {
        //Check if instance already exists
        if (_audioManagerInstance == null)
        {
            //if not, set instance to this
            _audioManagerInstance = this;
        }
        //If instance already exists and it's not this:
        else if (_audioManagerInstance != this)
        {
            Destroy(gameObject);   
        }
        
        //Sets this to not be destroyed when reloading scene
        DontDestroyOnLoad(gameObject);
    }
    
    private bool _slideOut;
    private bool _audioMute;
    private static readonly int SlideOut = Animator.StringToHash("SlideOut");

    public void Start()
    {
        AudioConfig();
    }

    private void AudioConfig()
    {
        
        volumeControl.onClick.AddListener(() =>
        {
            _slideOut = !_slideOut;
            animator.SetBool(SlideOut, _slideOut);
        });
        
        
        muteImage.SetActive(false);
        muteSwitch.onClick.AddListener(() =>
        {
            _audioMute = !_audioMute;
            audioSource.mute = _audioMute;
            muteImage.SetActive(_audioMute);

            if (_audioMute)
            {
                volumeControl.onClick.Invoke();
            }
        });
        
        
        volumeLevel.onValueChanged.AddListener(volume =>
        {
            audioSource.volume = volume;
            if (_audioMute)
            {
                muteSwitch.onClick.Invoke();
            }
        });
    }
}
