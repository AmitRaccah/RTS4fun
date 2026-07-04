#nullable enable
using NUnit.Framework;
using RTSLab.Core.Definitions;
using RTSLab.Core.Teams;
using RTSLab.Runtime.Teams;

namespace RTSLab.Tests.EditMode
{
    /// <summary>Unit tests for the pure relation rule <see cref="TeamRelationRules.Resolve"/>.</summary>
    [TestFixture]
    public sealed class TeamRelationRulesTests
    {
        private static RelationOverride Override(int teamA, int teamB, TeamRelation relation) =>
            new RelationOverride { teamA = teamA, teamB = teamB, relation = relation };

        [Test]
        public void Resolve_SameTeam_ReturnsSelf()
        {
            RelationOverride[] overrides = System.Array.Empty<RelationOverride>();

            TeamRelation result = TeamRelationRules.Resolve(new TeamId(1), new TeamId(1), overrides);

            Assert.AreEqual(TeamRelation.Self, result);
        }

        [Test]
        public void Resolve_SameTeam_IgnoresOverrides()
        {
            // Even if an override names this pair, identity wins.
            RelationOverride[] overrides = { Override(2, 2, TeamRelation.Enemy) };

            TeamRelation result = TeamRelationRules.Resolve(new TeamId(2), new TeamId(2), overrides);

            Assert.AreEqual(TeamRelation.Self, result);
        }

        [Test]
        public void Resolve_DifferentTeams_NoOverride_ReturnsEnemy()
        {
            RelationOverride[] overrides = System.Array.Empty<RelationOverride>();

            TeamRelation result = TeamRelationRules.Resolve(new TeamId(0), new TeamId(1), overrides);

            Assert.AreEqual(TeamRelation.Enemy, result);
        }

        [Test]
        public void Resolve_NeutralOverride_IsSymmetric()
        {
            RelationOverride[] overrides = { Override(0, 3, TeamRelation.Neutral) };

            TeamRelation forward = TeamRelationRules.Resolve(new TeamId(0), new TeamId(3), overrides);
            TeamRelation reverse = TeamRelationRules.Resolve(new TeamId(3), new TeamId(0), overrides);

            Assert.AreEqual(TeamRelation.Neutral, forward);
            Assert.AreEqual(TeamRelation.Neutral, reverse);
        }

        [Test]
        public void Resolve_AllyOverride_ReturnsAlly()
        {
            RelationOverride[] overrides = { Override(0, 1, TeamRelation.Ally) };

            TeamRelation forward = TeamRelationRules.Resolve(new TeamId(0), new TeamId(1), overrides);
            TeamRelation reverse = TeamRelationRules.Resolve(new TeamId(1), new TeamId(0), overrides);

            Assert.AreEqual(TeamRelation.Ally, forward);
            Assert.AreEqual(TeamRelation.Ally, reverse);
        }

        [Test]
        public void Resolve_UnrelatedTeams_WithUnrelatedOverride_ReturnsEnemy()
        {
            // Override exists but does not match the queried pair → default Enemy.
            RelationOverride[] overrides = { Override(0, 3, TeamRelation.Neutral) };

            TeamRelation result = TeamRelationRules.Resolve(new TeamId(1), new TeamId(2), overrides);

            Assert.AreEqual(TeamRelation.Enemy, result);
        }
    }
}
