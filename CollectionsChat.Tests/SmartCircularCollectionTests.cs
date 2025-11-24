using CollectionsChat.Shared.Collections;
using FluentAssertions;

using Xunit;

namespace CollectionsChat.Tests
{
    public class SmartCircularCollectionTests
    {
        [Fact]
        public void Add_WithinCapacity_ShouldKeepOrder()
        {
            var buffer = new SmartCircularCollection<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            buffer.Count.Should().Be(3);
            buffer.Should().ContainInOrder(1, 2, 3);
            buffer[0].Should().Be(1);
            buffer[2].Should().Be(3);
        }

        [Fact]
        public void Add_Overflow_ShouldOverwriteOldest()
        {
            var buffer = new SmartCircularCollection<int>(3);
            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            buffer.Add(4); // nadpisuje 1

            buffer.Count.Should().Be(3);
            buffer.Should().ContainInOrder(2, 3, 4);
        }

        [Fact]
        public void Remove_ShouldShiftElements()
        {
            var buffer = new SmartCircularCollection<int>(3);
            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            buffer.Remove(2).Should().BeTrue();

            buffer.Count.Should().Be(2);
            buffer.Should().ContainInOrder(1, 3);
        }

        [Fact]
        public void Clear_ShouldResetState()
        {
            var buffer = new SmartCircularCollection<int>(2);
            buffer.Add(5);
            buffer.Add(6);

            buffer.Clear();

            buffer.Count.Should().Be(0);
            buffer.Should().BeEmpty();
        }
    }
}
