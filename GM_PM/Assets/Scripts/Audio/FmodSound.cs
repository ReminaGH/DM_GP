using System;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace GMPM.Audio
{
    [Serializable]
    public class FmodSound
    {
        [SerializeField] private EventReference eventRef;

        private EventInstance instance;

        public bool IsSet => !eventRef.IsNull;

        public bool IsPlaying
        {
            get
            {
                if (!instance.isValid()) return false;
                instance.getPlaybackState(out PLAYBACK_STATE state);
                return state != PLAYBACK_STATE.STOPPED;
            }
        }

        public void PlayOneShot(Vector3 position)
        {
            if (IsSet) RuntimeManager.PlayOneShot(eventRef, position);
        }

        public void PlayOneShot(GameObject attachTo)
        {
            if (IsSet) RuntimeManager.PlayOneShotAttached(eventRef, attachTo);
        }

        public void Play(GameObject attachTo)
        {
            if (!IsSet || IsPlaying) return;

            if (!instance.isValid())
            {
                instance = RuntimeManager.CreateInstance(eventRef);
                RuntimeManager.AttachInstanceToGameObject(instance, attachTo);
            }
            instance.start();
        }

        public void Stop(bool fadeOut = true)
        {
            if (instance.isValid())
                instance.stop(fadeOut ? FMOD.Studio.STOP_MODE.ALLOWFADEOUT : FMOD.Studio.STOP_MODE.IMMEDIATE);
        }

        public void SetParameter(string name, float value)
        {
            if (instance.isValid())
                instance.setParameterByName(name, value);
        }

        public void Release()
        {
            if (!instance.isValid()) return;
            instance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            instance.release();
            instance.clearHandle();
        }
    }
}
