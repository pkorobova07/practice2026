using System;
using Xunit;
using Task04;

namespace task04tests
{
    public class SpaceshipTests
    {
        [Fact]
        public void Cruiser_ShouldHaveCorrectStats()
        {
            ISpaceship cruiser = new Cruiser();
            Assert.Equal(50, cruiser.Speed);
            Assert.Equal(100, cruiser.FirePower);
        }

        [Fact]
        public void Fighter_ShouldHaveCorrectStats()
        {
            ISpaceship fighter = new Fighter();
            Assert.Equal(100, fighter.Speed);
            Assert.Equal(50, fighter.FirePower);
        }

        [Fact]
        public void Fighter_ShouldBeFasterThanCruiser()
        {
            var fighter = new Fighter();
            var cruiser = new Cruiser();

            Assert.True(fighter.Speed > cruiser.Speed);
        }

        [Fact]
        public void Cruiser_ShouldHaveMoreFirePowerThanFighter()
        {
            var cruiser = new Cruiser();
            var fighter = new Fighter();
            Assert.True(cruiser.FirePower > fighter.FirePower);
        }

        [Fact]
        public void Cruiser_MoveForward_ShouldNotThrowException()
        {
            ISpaceship cruiser = new Cruiser();
            var exception = Record.Exception(() => cruiser.MoveForward());
            Assert.Null(exception);
        }

        [Fact]
        public void Fighter_MoveForward_ShouldNotThrowException()
        {
            ISpaceship fighter = new Fighter();
            var exception = Record.Exception(() => fighter.MoveForward());
            Assert.Null(exception);
        }

        [Fact]
        public void Cruiser_Rotate_ShouldNotThrowException()
        {
            ISpaceship cruiser = new Cruiser();
            var exception = Record.Exception(() => cruiser.Rotate(45));
            Assert.Null(exception);
        }

        [Fact]
        public void Fighter_Rotate_ShouldNotThrowException()
        {
            ISpaceship fighter = new Fighter();
            var exception = Record.Exception(() => fighter.Rotate(90));
            Assert.Null(exception);
        }

        [Fact]
        public void Cruiser_Fire_ShouldNotThrowException()
        {
            ISpaceship cruiser = new Cruiser();
            var exception = Record.Exception(() => cruiser.Fire());
            Assert.Null(exception);
        }

        [Fact]
        public void Fighter_Fire_ShouldNotThrowException()
        {
            ISpaceship fighter = new Fighter();
            var exception = Record.Exception(() => fighter.Fire());
            Assert.Null(exception);
        }

        [Fact]
        public void Cruiser_ShouldImplementISpaceshipInterface()
        {
            var cruiser = new Cruiser();
            Assert.IsAssignableFrom<ISpaceship>(cruiser);
        }

        [Fact]
        public void Fighter_ShouldImplementISpaceshipInterface()
        {
            var fighter = new Fighter();
            Assert.IsAssignableFrom<ISpaceship>(fighter);
        }

        [Fact]
        public void MultipleShips_ShouldEachHaveCorrectStats()
        {
            ISpaceship[] ships = new ISpaceship[]
            {
                new Cruiser(),
                new Fighter(),
                new Cruiser(),
                new Fighter()
            };
            Assert.Equal(50, ships[0].Speed);
            Assert.Equal(100, ships[0].FirePower);
            Assert.Equal(100, ships[1].Speed);
            Assert.Equal(50, ships[1].FirePower);
            Assert.Equal(50, ships[2].Speed);
            Assert.Equal(100, ships[2].FirePower);
            Assert.Equal(100, ships[3].Speed);
            Assert.Equal(50, ships[3].FirePower);
        }
    }
}