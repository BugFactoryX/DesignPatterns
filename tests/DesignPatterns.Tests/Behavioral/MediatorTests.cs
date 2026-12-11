namespace DesignPatterns.Tests.Behavioral;

public sealed class MediatorTests
{
    [Fact]
    public void TheRoomRoutesToOtherParticipantsAndSkipsTheSender()
    {
        var room = new ChatRoom();
        var alice = room.Join("Alice");
        var bob = room.Join("Bob");
        var carol = room.Join("Carol");

        alice.Send("Hello");

        Assert.Empty(alice.Messages);
        Assert.Equal("Alice: Hello", Assert.Single(bob.Messages));
        Assert.Equal("Alice: Hello", Assert.Single(carol.Messages));
    }

    [Fact]
    public void AParticipantFromAnotherRoomCannotSendThroughThisRoom()
    {
        var room = new ChatRoom();
        var alice = room.Join("Alice");
        var otherRoom = new ChatRoom();
        var visitor = otherRoom.Join("Alice");

        Assert.Throws<InvalidOperationException>(() => room.Send(visitor, "Hello"));
        Assert.Empty(alice.Messages);
    }
}
