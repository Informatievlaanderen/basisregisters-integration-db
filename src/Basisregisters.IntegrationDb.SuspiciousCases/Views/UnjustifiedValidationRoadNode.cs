namespace Basisregisters.IntegrationDb.SuspiciousCases.Views
{
    using Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UnjustifiedValidationRoadNode : SuspiciousCase
    {
        public int RoadNodePersistentLocalId { get; set; }

        public override Category Category => Category.RoadNode;
    }

    public sealed class UnjustifiedValidationRoadNodeConfiguration : IEntityTypeConfiguration<UnjustifiedValidationRoadNode>
    {
        public void Configure(EntityTypeBuilder<UnjustifiedValidationRoadNode> builder)
        {
            builder
                .ToView(ViewName, Schema.SuspiciousCases)
                .HasNoKey()
                .ToSqlQuery(@$"
                            SELECT
                                persistent_local_id,
                                road_node_persistent_local_id,
                                nis_code,
                                CONCAT('Wegknoop-', road_node_persistent_local_id) as description
                            FROM {Schema.SuspiciousCases}.{ViewName}");

            builder.Property(x => x.PersistentLocalId).HasColumnName("persistent_local_id");
            builder.Property(x => x.RoadNodePersistentLocalId).HasColumnName("road_node_persistent_local_id");
            builder.Property(x => x.NisCode).HasColumnName("nis_code");
            builder.Property(x => x.Description).HasColumnName("description");
        }

        public const string ViewName = "view_unjustified_validation_road_node";

        // Which road nodes are unjustified is decided by the road registry, which keeps a row for each of them. The
        // municipality is the one that maintains one of the two road segments the road node lies between: a road node
        // between the roads of two municipalities is a case for both.
        public const string Create = $@"
            DROP VIEW IF EXISTS {Schema.SuspiciousCases}.{ViewName};
            CREATE VIEW {Schema.SuspiciousCases}.{ViewName} AS
            SELECT DISTINCT
                CAST(rn.road_node_id as varchar) AS persistent_local_id,
                rn.road_node_id AS road_node_persistent_local_id,
                muni.nis_code AS nis_code
            FROM {SchemaLatestItems.UnjustifiedValidationRoadNodes} rn
            JOIN {SchemaLatestItems.RoadSegmentV2} rs on
                rs.id in (rn.road_segment_id_1, rn.road_segment_id_2)
                and rs.is_removed = false
            CROSS JOIN LATERAL jsonb_array_elements(rs.attributes -> 'maintenanceAuthorityId') as maintainer
            JOIN {SchemaLatestItems.Municipality} as muni on
                CAST(muni.nis_code as varchar) = maintainer ->> 'value'
                and muni.is_removed = false
            ;";
    }
}
