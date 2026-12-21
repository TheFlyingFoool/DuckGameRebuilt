using System.Collections.Generic;

namespace DuckGame
{
    /// <summary>
    /// The RumbleManager keeps a list of RumbleEvents added through AddRumbleEvent calls, and each frame evaluates each event,
    /// looking for profiles it should effect.
    /// 
    /// The intensity of a rumble is affected by duration or distance, depending on the type.
    /// 
    /// The modified intensity of every rumble affecting a Profile is added to that Profile's active controller, and then each controller
    /// is Rumbled at the intensity specified in this accumulated value.
    /// 
    /// RumbleEvents can be added as :
    /// - positional (find all Profiles with ducks nearby to the rumble's position and rumble them, modifying the intensity by distance falloff
    /// - profile (rumble the specified profile. If no profile is set, rumble all active profiles)
    /// </summary>
    public static class RumbleManager
    {
        private const float RUMBLE_DISTANCE_MAX = 512f;
        private const float RUMBLE_DISTANCE_MIN = 32f;
        private static List<RumbleEvent> ListRumbleEvents = new List<RumbleEvent>();

        /// <summary>
        /// Evaluates whether we're in a "game" setting, in regards to rumble
        /// Either in an actual match level, or in team select 2
        /// </summary>

        //private static bool isInGameForRumble() => Level.core.gameInProgress || Level.current is TeamSelect2;

        /// <summary>
        ///  Add a Rumble Event after all properties have been set.
        /// </summary>
        public static void AddRumbleEvent(RumbleEvent rumbleEvent)
        {
            if (rumbleEvent.intensityInitial <= 0)
                return;
            ListRumbleEvents.Add(rumbleEvent);
        }

        /// <summary>
        /// Add a Rumble that will affect all Profiles whose duck is near the rumble's position (with distance attenuation)
        /// Positional rumbles are always type Gameplay.
        /// </summary>
        public static void AddRumbleEvent(Vec2 positionToSet, RumbleEvent rumbleEvent)
        {
            rumbleEvent.position = new Vec2?(positionToSet);
            rumbleEvent.type = RumbleType.Gameplay;
            AddRumbleEvent(rumbleEvent);
        }

        /// <summary>Add a Rumble for a specific profile.</summary>
        public static void AddRumbleEvent(Profile profileToRumble, RumbleEvent rumbleEvent)
        {
            if (profileToRumble == null || !profileToRumble.localPlayer)
                return;
            rumbleEvent.profile = profileToRumble;
            AddRumbleEvent(rumbleEvent);
        }

        /// <summary>Add a rumble for all profiles</summary>
        public static void AddRumbleEventForAll(RumbleEvent rumbleEvent) => AddRumbleEvent(rumbleEvent);

        public static void ClearRumbles(RumbleType? rumbleType)
        {
            if (rumbleType.HasValue)
                ListRumbleEvents.RemoveAll(rumble =>
               {
                   int type = (int)rumble.type;
                   RumbleType? nullable = rumbleType;
                   int valueOrDefault = (int)nullable.GetValueOrDefault();
                   return type == valueOrDefault & nullable.HasValue;
               });
            else
                ListRumbleEvents.Clear();
        }

        /// <summary>
        /// Each frame we total up the intensities from various rumbles and add them to a device for a total intensity to rumble the controller by.
        /// </summary>
        private static void AddIntensityToDevice(InputDevice controllerToSet, float intensityToAdd)
        {
            if (controllerToSet == null)
                return;
            controllerToSet.rumbleIntensity += intensityToAdd;
        }

        private static readonly List<Profile> _activeScratch = new List<Profile>(8);

        public static void Update()
        {
            if (!Graphics.inFocus)
            {
                ClearRumbles(new RumbleType?());
            }
            else
            {
                List<Profile> active = _activeScratch;
                active.Clear();
                Profiles.core.FillActive(active);
                for (int i = 0; i < active.Count; i++)
                {
                    Profile profile = active[i];
                    if (profile.inputProfile != null && profile.inputProfile.lastActiveDevice != null)
                        profile.inputProfile.lastActiveDevice.rumbleIntensity = 0f;
                }
                for (int index = ListRumbleEvents.Count - 1; index >= 0; --index)
                {
                    RumbleEvent listRumbleEvent = ListRumbleEvents[index];
                    if (listRumbleEvent.type != RumbleType.Gameplay || !MonoMain.shouldPauseGameplay)
                    {
                        if (listRumbleEvent.position.HasValue)
                        {
                            for (int i = 0; i < active.Count; i++)
                            {
                                Profile profile = active[i];
                                if (profile.localPlayer && profile.duck != null && (listRumbleEvent.profile == null || listRumbleEvent.profile == profile))
                                {
                                    float num1 = Vec2.Distance(listRumbleEvent.position.Value, profile.duck.cameraPosition);
                                    float num2 = 1f;
                                    if (num1 > 32f)
                                    {
                                        if (num1 <= 512f)
                                            num2 = (float)(1f - (num1 - 32f > 0 ? num1 - 32f : 0) / 512f);
                                        else
                                            continue;
                                    }
                                    AddIntensityToDevice(profile.inputProfile.lastActiveDevice, listRumbleEvent.intensityCurrent * (num2 * num2));
                                }
                            }
                        }
                        else if (listRumbleEvent.profile == null)
                        {
                            for (int i = 0; i < active.Count; i++)
                            {
                                Profile profile = active[i];
                                if (profile.inputProfile != null && profile.localPlayer && profile.inputProfile.lastActiveDevice != null)
                                    AddIntensityToDevice(profile.inputProfile.lastActiveDevice, listRumbleEvent.intensityCurrent);
                            }
                        }
                        else if (listRumbleEvent.profile != null && listRumbleEvent.profile.inputProfile != null && listRumbleEvent.profile.inputProfile.lastActiveDevice != null)
                            AddIntensityToDevice(listRumbleEvent.profile.inputProfile.lastActiveDevice, listRumbleEvent.intensityCurrent);
                        if (!listRumbleEvent.Update())
                            ListRumbleEvents.RemoveAt(index);
                    }
                }
                if (Options.Data.rumbleIntensity > 0)
                {
                    for (int i = 0; i < active.Count; i++)
                    {
                        Profile profile = active[i];
                        if (profile.inputProfile != null)
                        {
                            InputDevice lastActiveDevice = profile.inputProfile.lastActiveDevice;
                            lastActiveDevice?.Rumble(lastActiveDevice.rumbleIntensity * lastActiveDevice.RumbleIntensityModifier(), lastActiveDevice.rumbleIntensity * lastActiveDevice.RumbleIntensityModifier());
                        }
                    }
                }
                active.Clear();
            }
        }
    }
}
