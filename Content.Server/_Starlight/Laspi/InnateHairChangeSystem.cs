using System.Linq;
using Content.Shared._Starlight.Laspi;
using Content.Shared.Actions;
using Content.Shared.Body;
using Content.Shared.Humanoid;
using Content.Shared.Humanoid.Markings;
using Content.Shared.MagicMirror;

namespace Content.Server._Starlight.Laspi;

/// <summary>
/// System that handles the InnateHairChangeComponent, which allows an entity to change their hair/facial hair using the magic mirror UI.
/// This is primarily used only on Slime and Slime-like species, but there's nothing stopping you from adding it to other species if you wanna be a hair wizard or something. :3
/// </summary>
public sealed class InnateHairChangeSystem : EntitySystem
{
    [Dependency] private MagicMirrorSystem _magicMirror = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<InnateHairChangeComponent, InnateHairChangeActionEvent>(OnHairAction);
    }

    private void OnHairAction(Entity<InnateHairChangeComponent> ent, ref InnateHairChangeActionEvent args)
    {
        if (args.Handled)
            return;

        if (!TryComp(ent.Owner, out MagicMirrorComponent? mirror))
            return;

        _magicMirror.OpenMagicMirror((ent.Owner, mirror), ent.Owner);

        args.Handled = true;
    }
}
