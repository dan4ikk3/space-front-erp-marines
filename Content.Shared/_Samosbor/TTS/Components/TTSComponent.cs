using Robust.Shared.GameStates;
using Robust.Shared.IoC;
using Robust.Shared.Prototypes;
using Robust.Shared.ViewVariables;

namespace Content.Shared._Samosbor.TTS;

/// <summary>
/// Apply TTS for entity chat say messages
/// </summary>
[RegisterComponent, NetworkedComponent]
// ReSharper disable once InconsistentNaming
public sealed partial class TTSComponent : Component
{
    /// <summary>
    /// Prototype of used voice for TTS.
    /// </summary>
    [DataField("voice"), ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<TTSVoicePrototype>? VoicePrototypeId { get; set; } = "father_grigori"; // Samosbor-edit: дефолт из NTTS-списка

    /// <summary>
    /// Строковое представление <see cref="VoicePrototypeId"/> для ручного ввода и сброса голоса в null через View Variables.
    /// Пустая строка или пробелы сбрасывают голос, несуществующий ID игнорируется.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public string? VoiceId
    {
        get => VoicePrototypeId?.Id;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                VoicePrototypeId = null;
                return;
            }

            var id = new ProtoId<TTSVoicePrototype>(value.Trim());
            if (IoCManager.Resolve<IPrototypeManager>().HasIndex(id))
                VoicePrototypeId = id;
        }
    }
}
