using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace AGDL.Reference.Tests
{
    public class GameRulesTests
    {
        [Test] public void JumpApexEquation() => Assert.That(GameRules.JumpSpeed(2f, 10f), Is.EqualTo(Math.Sqrt(40)).Within(1e-5));
        [Test] public void JumpRejectsInvalidGravity() => Assert.Throws<ArgumentOutOfRangeException>(() => GameRules.JumpSpeed(2f, 0));
        [Test] public void TransferPreservesTotalAndRejectsInsufficient() {
            int from = 8, to = 2;
            Assert.IsTrue(GameRules.TryTransfer(ref from, ref to, 3));
            Assert.AreEqual(5, from); Assert.AreEqual(5, to);
            Assert.IsFalse(GameRules.TryTransfer(ref from, ref to, 6));
            Assert.AreEqual(10, from + to);
        }
        [Test] public void TransferRejectsOverflow() {
            int from = 1, to = int.MaxValue;
            Assert.IsFalse(GameRules.TryTransfer(ref from, ref to, 1));
            Assert.AreEqual(1, from); Assert.AreEqual(int.MaxValue, to);
        }
        [Test] public void BfsFindsShortestAndUnreachable() {
            IReadOnlyList<int>[] graph = {new[]{1,2}, new[]{3}, new[]{1}, new[]{0}, Array.Empty<int>()};
            CollectionAssert.AreEqual(new[]{0,1,3}, GameRules.ShortestUnitPath(graph,0,3));
            CollectionAssert.IsEmpty(GameRules.ShortestUnitPath(graph,0,4));
            CollectionAssert.AreEqual(new[]{2}, GameRules.ShortestUnitPath(graph,2,2));
        }
        [Test] public void TopologicalOrderRejectsCycle() {
            IReadOnlyList<int>[] good = {new[]{1,2}, new[]{2}, Array.Empty<int>()};
            Assert.IsTrue(GameRules.TryTopologicalOrder(good,out var order));
            CollectionAssert.AreEqual(new[]{0,1,2}, order);
            IReadOnlyList<int>[] cycle = {new[]{1}, new[]{0}};
            Assert.IsFalse(GameRules.TryTopologicalOrder(cycle,out order));
            Assert.IsEmpty(order);
        }
        [Test] public void ShuffleRetainsMultiplicityAndReplays() {
            var a = new[]{1,1,2,3,4}; var b = (int[])a.Clone();
            GameRules.Shuffle(a,new Random(123)); GameRules.Shuffle(b,new Random(123));
            CollectionAssert.AreEqual(a,b); CollectionAssert.AreEquivalent(new[]{1,1,2,3,4},a);
        }
        [Test] public void CompactionRetainsOrder() {
            var a = new[]{-1,2,-1,3,4}; Assert.AreEqual(3,GameRules.CompactColumn(a));
            CollectionAssert.AreEqual(new[]{2,3,4,-1,-1},a);
        }
        [Test] public void SlidingParityOddAndEven() {
            Assert.IsTrue(GameRules.SlidingPuzzleSolvable(new[]{1,2,3,4,5,6,7,8,0},3));
            Assert.IsFalse(GameRules.SlidingPuzzleSolvable(new[]{2,1,3,4,5,6,7,8,0},3));
            Assert.IsTrue(GameRules.SlidingPuzzleSolvable(new[]{1,2,0,3},2));
            Assert.IsFalse(GameRules.SlidingPuzzleSolvable(new[]{2,1,3,0},2));
        }
        [TestCase(-0.02,2)] [TestCase(0.02,2)] [TestCase(0.05,1)] [TestCase(0.051,0)]
        public void TimingBoundary(double offset,int expected) => Assert.AreEqual(expected,GameRules.TimingGrade(offset,0.02,0.05));
        [Test] public void DamageSaturatesAndRejectsInvalid() {
            Assert.AreEqual(0, GameRules.ApplyDamage(10,20));
            Assert.AreEqual(8, GameRules.ApplyDamage(10,2));
            Assert.Throws<ArgumentOutOfRangeException>(() => GameRules.ApplyDamage(10,-1));
        }
        [Test] public void CheckpointsRejectSkipAndWrap() {
            Assert.AreEqual(0,GameRules.NextCheckpoint(0,2,3,out bool lap)); Assert.IsFalse(lap);
            Assert.AreEqual(1,GameRules.NextCheckpoint(0,0,3,out lap)); Assert.IsFalse(lap);
            Assert.AreEqual(0,GameRules.NextCheckpoint(2,2,3,out lap)); Assert.IsTrue(lap);
        }
    }
}
