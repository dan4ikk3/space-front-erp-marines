using Robust.Shared.ViewVariables;

namespace Content.Shared.VoiceMask;

public sealed partial class VoiceMaskComponent
{
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public string VoiceId = "father_grigori";
}
