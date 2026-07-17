using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Task03;

namespace task03tests
{
    public class IteratorTests
    {
        [Fact]
        public void CustomCollection_GetEnumerator_ReturnsAllItems()
        {
            var collection = new CustomCollection<int>();
            collection.Add(1);
            collection.Add(2);
            var result = new List<int>();
            foreach (var item in collection)
            {
                result.Add(item);
            }
            Assert.Equal(new[] { 1, 2 }, result);
        }

        [Fact]
        public void CustomCollection_GetEnumerator_ReturnsEmpty_WhenCollectionEmpty()
        {
 
            var collection = new CustomCollection<int>();
            var result = collection.ToList();
            Assert.Empty(result);
        }

        [Fact]
        public void GetReverseEnumerator_ReturnsItemsInReverseOrder()
        {
            var collection = new CustomCollection<int>();
            collection.Add(1);
            collection.Add(2);
            collection.Add(3);

            var result = collection.GetReverseEnumerator().ToList();
            Assert.Equal(new[] { 3, 2, 1 }, result);
        }

        [Fact]
        public void GetReverseEnumerator_ReturnsEmpty_WhenCollectionEmpty()
        {
            var collection = new CustomCollection<int>();
            var result = collection.GetReverseEnumerator().ToList();
            Assert.Empty(result);
        }

        [Fact]
        public void GenerateSequence_ReturnsCorrectSequence()
        {
            var sequence = CustomCollection<int>.GenerateSequence(5, 3).ToList();
            Assert.Equal(new[] { 5, 6, 7 }, sequence);
        }

        [Fact]
        public void GenerateSequence_ReturnsSingleElement_WhenCountIsOne()
        {
            var sequence = CustomCollection<int>.GenerateSequence(10, 1).ToList();
            Assert.Equal(new[] { 10 }, sequence);
        }

        [Fact]
        public void GenerateSequence_ReturnsEmpty_WhenCountIsZero()
        {
            var sequence = CustomCollection<int>.GenerateSequence(5, 0).ToList();
            Assert.Empty(sequence);
        }

        [Fact]
        public void FilterAndSort_ReturnsFilteredAndSortedItems()
        {
            var collection = new CustomCollection<int>();
            collection.Add(3);
            collection.Add(1);
            collection.Add(2);
            collection.Add(4);
            var result = collection.FilterAndSort(x => x > 1, x => x).ToList();
            Assert.Equal(new[] { 2, 3, 4 }, result);
        }

        [Fact]
        public void FilterAndSort_ReturnsEmpty_WhenNoItemsMatchPredicate()
        {
            var collection = new CustomCollection<int>();
            collection.Add(1);
            collection.Add(2);
            var result = collection.FilterAndSort(x => x > 10, x => x).ToList();
            Assert.Empty(result);
        }

        [Fact]
        public void FilterAndSort_WithStrings_SortsAlphabetically()
        {
            var collection = new CustomCollection<string>();
            collection.Add("banana");
            collection.Add("apple");
            collection.Add("cherry");
            var result = collection.FilterAndSort(x => true, x => x).ToList();
            Assert.Equal(new[] { "apple", "banana", "cherry" }, result);
        }

        [Fact]
        public void Remove_RemovesItemFromCollection()
        {
            var collection = new CustomCollection<int>();
            collection.Add(1);
            collection.Add(2);
            bool result = collection.Remove(1);
            var remaining = collection.ToList();
            Assert.True(result);
            Assert.Equal(new[] { 2 }, remaining);
        }

        [Fact]
        public void Count_ReturnsCorrectNumberOfItems()
        {
            var collection = new CustomCollection<int>();
            collection.Add(1);
            collection.Add(2);
            int count = collection.Count;
            Assert.Equal(2, count);
        }

        [Fact]
        public void Clear_RemovesAllItems()
        {
            var collection = new CustomCollection<int>();
            collection.Add(1);
            collection.Add(2);
            collection.Clear();
            Assert.Empty(collection);
            Assert.Equal(0, collection.Count);
        }
    }
}
