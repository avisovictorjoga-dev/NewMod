using MiraAPI.Roles;
using MiraAPI.Utilities;
using UnityEngine;

namespace NewMod.Roles.NeutralRoles;

public class Glutao : CrewmateRole, ICustomRole
{
    public string RoleName => "Glutão";

    public string RoleDescription =>
        "Engole jogadores próximos.";

    public string RoleLongDescription =>
        "Engula jogadores e liberte todos quando for eliminado.";

    public Color RoleColor => Color.blue;

    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;

    public RoleOptionsGroup RoleOptionsGroup { get; } =
        RoleOptionsGroup.Neutral;

    public CustomRoleConfiguration Configuration =>
        new(this)
        {
            MaxRoleCount = 1,
            CanGetKilled = true,
            UseVanillaKillButton = false,
            CanUseVent = false,
            DefaultChance = 0
        };
}
