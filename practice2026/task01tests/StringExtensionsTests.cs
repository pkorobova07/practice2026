using Xunit;
using StringExtensionsNamespace;

namespace task01tests
{
    public class StringExtensionsTests
    {
        [Fact]
        public void IsPalindrome_ShouldReturnTrue_ForClassicPalindrome()
        {
            string input = "А роза упала на лапу Азора";
            bool result = input.IsPalindrome();
            Assert.True(result);
        }

        [Fact]
        public void IsPalindrome_ShouldReturnFalse_ForNonPalindrome()
        {
            string input = "hello";
            bool result = input.IsPalindrome();
            Assert.False(result);
        }

        [Fact]
        public void IsPalindrome_ShouldReturnTrue_ForSimplePalindrome()
        {
            string input = "Radar";
            bool result = input.IsPalindrome();
            Assert.True(result);
        }

        [Fact]
        public void IsPalindrome_ShouldReturnFalse_ForEmptyString()
        {
            string input = "";
            bool result = input.IsPalindrome();
            Assert.False(result);
        }

        [Fact]
        public void IsPalindrome_ShouldReturnFalse_ForNullString()
        {
            string input = null;
            bool result = input.IsPalindrome();
            Assert.False(result);
        }

        [Fact]
        public void IsPalindrome_ShouldIgnorePunctuation()
        {
            string input = "A man, a plan, a canal: Panama";
            bool result = input.IsPalindrome();
            Assert.True(result);
        }
    }
}
