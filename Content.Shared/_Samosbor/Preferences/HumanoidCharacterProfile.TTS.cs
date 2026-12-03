using System;
using Content.Shared._Samosbor.TTS;
using Content.Shared.Chat.Prototypes;
using Content.Shared.Humanoid;
using Robust.Shared.Prototypes;

namespace Content.Shared.Preferences;

public sealed partial class HumanoidCharacterProfile
{
    public const string DefaultTTSVoice = "father_grigori";

    [DataField]
    public string TTSVoice { get; set; } = DefaultTTSVoice;

    public HumanoidCharacterProfile WithVoice(string voice)
    {
        return new(this) { TTSVoice = voice };
    }

    public static bool CanHaveVoice(TTSVoicePrototype voice, ProtoId<EmoteSoundsPrototype> voicePrototype)
    {
        if (voice.Sex == Sex.Unsexed)
            return true;

        var protoId = voicePrototype.Id;
        if (protoId.StartsWith("Unisex", StringComparison.OrdinalIgnoreCase))
            return true;

        return voice.Sex switch
        {
            Sex.Male => protoId.StartsWith("Male", StringComparison.OrdinalIgnoreCase),
            Sex.Female => protoId.StartsWith("Female", StringComparison.OrdinalIgnoreCase),
            _ => false,
        };
    }

    public static bool CanHaveVoice(TTSVoicePrototype voice, string voicePrototype)
    {
        return CanHaveVoice(voice, new ProtoId<EmoteSoundsPrototype>(voicePrototype));
    }

    public static string GetDefaultTTSVoice(
        IPrototypeManager prototypeManager,
        ProtoId<EmoteSoundsPrototype> voicePrototype)
    {
        foreach (var voice in prototypeManager.EnumeratePrototypes<TTSVoicePrototype>())
        {
            if (voice.RoundStart && CanHaveVoice(voice, voicePrototype))
                return voice.ID;
        }

        return DefaultTTSVoice;
    }

    public void EnsureValidTTSVoice(IPrototypeManager prototypeManager)
    {
        if (!prototypeManager.TryIndex<TTSVoicePrototype>(TTSVoice, out var voice)
            || !CanHaveVoice(voice, Voice))
        {
            TTSVoice = GetDefaultTTSVoice(prototypeManager, Voice);
        }
    }
}
