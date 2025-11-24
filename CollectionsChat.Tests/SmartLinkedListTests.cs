using CollectionsChat.Shared.Collections;
using FluentAssertions;

using Xunit;

namespace CollectionsChat.Tests
{
    public class SmartLinkedListTests
    {
        [Fact]
        public void AddFirst_And_AddLast_ShouldMaintainOrder()
        {
            var list = new SmartLinkedList<string>();
            list.AddLast("b");
            list.AddFirst("a");
            list.AddLast("c");

            list.Count.Should().Be(3);
            list.Should().ContainInOrder("a", "b", "c");
        }

        [Fact]
        public void Remove_ShouldRemoveFirstMatch()
        {
            var list = new SmartLinkedList<int>();
            list.AddLast(1);
            list.AddLast(2);
            list.AddLast(3);

            list.Remove(2).Should().BeTrue();

            list.Count.Should().Be(2);
            list.Should().ContainInOrder(1, 3);
        }

        [Fact]
        public void RemoveFirst_ShouldReturnDefaultWhenEmpty()
        {
            var list = new SmartLinkedList<int>();
            list.RemoveFirst().Should().Be(0);
            list.Count.Should().Be(0);
        }

        [Fact]
        public void Clear_ShouldResetList()
        {
            var list = new SmartLinkedList<int>();
            list.AddLast(4);
            list.AddLast(5);

            list.Clear();

            list.Count.Should().Be(0);
            list.Should().BeEmpty();
        }
    }
}
