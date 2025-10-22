using System.Linq;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource knockAudio;
    [SerializeField] private AudioSource angryAudio;
    [SerializeField] private AudioSource instructionAudio;
    [SerializeField] private AudioSource foundTargetAudio;
    [SerializeField] private AudioSource easyMusicAudio;
    [SerializeField] private AudioSource mediumMusicAudio;
    [SerializeField] private AudioSource hardMusicAudio;

    private void OnEnable()
    {
        EventManager.OnPhoneEnded += playKnockSound;
        EventManager.OnTrayOpen += playKnockSound;
        EventManager.OnDiscInserted += playInstructionSound;
        EventManager.OnTargetFound += playTargetFoundSound;
        EventManager.OnIncorrectTargetFound += playIncorrectTargetSound;
        EventManager.OnTargetFound += MusicHandler;
        EventManager.OnDiscInserted += MusicHandler;
    }
        

    private void OnDisable()
    {
        EventManager.OnPhoneEnded -= playKnockSound;
        EventManager.OnTrayOpen -= playKnockSound;
        EventManager.OnDiscInserted -= playInstructionSound;
        EventManager.OnTargetFound -= playTargetFoundSound;
        EventManager.OnIncorrectTargetFound -= playIncorrectTargetSound;
        EventManager.OnTargetFound -= MusicHandler;
        EventManager.OnDiscInserted -= MusicHandler;

    }

    private void StopAllAudioExcept(params AudioSource[] exceptions)
    {
        if (knockAudio && !exceptions.Contains(knockAudio)) knockAudio.Stop();
        if (angryAudio && !exceptions.Contains(angryAudio)) angryAudio.Stop();
        if (instructionAudio && !exceptions.Contains(instructionAudio)) instructionAudio.Stop();
        if (foundTargetAudio && !exceptions.Contains(foundTargetAudio)) foundTargetAudio.Stop();
    }
    private void playKnockSound()
    {
        if (knockAudio && !knockAudio.isPlaying && !foundTargetAudio.isPlaying) knockAudio.Play();
    }

    private void playTargetFoundSound(int discNumber)
    {
        StopAllAudioExcept(foundTargetAudio);
        if (foundTargetAudio && !foundTargetAudio.isPlaying)
        {
            foundTargetAudio.Play();
        }
    }
    private void playIncorrectTargetSound()
    {
        StopAllAudioExcept(angryAudio, easyMusicAudio, mediumMusicAudio, hardMusicAudio);
        if (angryAudio && !angryAudio.isPlaying) angryAudio.Play();
    }
    private void playInstructionSound(int discNumber)
    {
        StopAllAudioExcept(instructionAudio);
        if (instructionAudio && !instructionAudio.isPlaying) instructionAudio.Play();
    }

    private void MusicHandler(int discNumber)
    {
        if (discNumber == 1 && easyMusicAudio != null && !easyMusicAudio.isPlaying)
        {
            easyMusicAudio.Play();
        }
        else if (discNumber == 2 && mediumMusicAudio != null && !mediumMusicAudio.isPlaying)
        {
            easyMusicAudio.Stop();
            mediumMusicAudio.Play();
        }
        else if (discNumber == 3 && hardMusicAudio != null && !hardMusicAudio.isPlaying)
        {
            easyMusicAudio.Stop();
            mediumMusicAudio.Stop();
            hardMusicAudio.Play();
        }
    }
}

