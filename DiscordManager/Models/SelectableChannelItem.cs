using CommunityToolkit.Mvvm.ComponentModel;

namespace DiscordManager.Models;

public partial class SelectableChannelItem : ObservableObject
{
    public DiscordChannel Channel { get; }

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private bool _isWhitelisted;

    [ObservableProperty]
    private int _deletedCount;

    [ObservableProperty]
    private string _statusBadge = string.Empty;

    public SelectableChannelItem(DiscordChannel channel, bool isWhitelisted)
    {
        Channel = channel;
        _isWhitelisted = isWhitelisted;
    }

    public string Id => Channel.Id;
    public string DisplayName => Channel.DisplayName;
    public string Subtitle => Channel.Subtitle;
    public string IconUrl => Channel.IconUrl;
    public bool IsGroupDm => Channel.IsGroupDm;
    public int MemberCount => Channel.MemberCount;
    public string TypeBadge => Channel.IsGroupDm ? "GROUP" : "DM";
}

public partial class GroupMemberItem : ObservableObject
{
    public DiscordUser User { get; }
    public bool IsOwner { get; }
    public bool CanKick { get; }

    public GroupMemberItem(DiscordUser user, bool isOwner, bool canKick)
    {
        User = user;
        IsOwner = isOwner;
        CanKick = canKick;
    }

    public string Id => User.Id;
    public string DisplayName => User.DisplayName;
    public string Handle => User.Handle;
    public string AvatarUrl => User.AvatarUrl;
}
