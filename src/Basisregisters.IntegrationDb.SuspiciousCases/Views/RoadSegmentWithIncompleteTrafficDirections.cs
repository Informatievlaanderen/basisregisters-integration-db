namespace Basisregisters.IntegrationDb.SuspiciousCases.Views
{
    using Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class RoadSegmentWithIncompleteTrafficDirections : SuspiciousCase
    {
        public int RoadSegmentPersistentLocalId { get; set; }

        public override Category Category => Category.RoadSegment;
    }

    public sealed class RoadSegmentWithIncompleteTrafficDirectionsConfiguration : IEntityTypeConfiguration<RoadSegmentWithIncompleteTrafficDirections>
    {
        public void Configure(EntityTypeBuilder<RoadSegmentWithIncompleteTrafficDirections> builder)
        {
            builder
                .ToView(ViewName, Schema.SuspiciousCases)
                .HasNoKey()
                .ToSqlQuery(@$"
                            SELECT
                                persistent_local_id,
                                road_segment_persistent_local_id,
                                nis_code,
                                CONCAT('Wegsegment-', road_segment_persistent_local_id) as description
                            FROM {Schema.SuspiciousCases}.{ViewName}");

            builder.Property(x => x.PersistentLocalId).HasColumnName("persistent_local_id");
            builder.Property(x => x.RoadSegmentPersistentLocalId).HasColumnName("road_segment_persistent_local_id");
            builder.Property(x => x.NisCode).HasColumnName("nis_code");
            builder.Property(x => x.Description).HasColumnName("description");
        }

        public const string ViewName = "view_road_segment_with_incomplete_traffic_directions";

        // Niet gekend (-8) for cars, bikes or pedestrians, anywhere on the road segment. Only for a road segment that is
        // gepland (10), gerealiseerd (11) or buiten gebruik (13).
        public const string Create = $@"
            DROP VIEW IF EXISTS {Schema.SuspiciousCases}.{ViewName};
            CREATE VIEW {Schema.SuspiciousCases}.{ViewName} AS
            SELECT DISTINCT
                CAST(rs.id as varchar) AS persistent_local_id,
                rs.id AS road_segment_persistent_local_id,
                muni.nis_code AS nis_code
            FROM {SchemaLatestItems.RoadSegmentV2} rs
            CROSS JOIN LATERAL jsonb_array_elements(rs.attributes -> 'maintenanceAuthorityId') as maintainer
            JOIN {SchemaLatestItems.Municipality} as muni on
                CAST(muni.nis_code as varchar) = maintainer ->> 'value'
                and muni.is_removed = false
            WHERE
                rs.is_removed = false
                and rs.status_id in (10, 11, 13)
                and exists (
                    SELECT 1
                    FROM jsonb_array_elements(
                        coalesce(rs.attributes -> 'carTrafficDirection', '[]'::jsonb)
                        || coalesce(rs.attributes -> 'bikeTrafficDirection', '[]'::jsonb)
                        || coalesce(rs.attributes -> 'pedestrianTrafficDirection', '[]'::jsonb)) as traffic
                    WHERE (traffic ->> 'value')::int = -8
                )
            ;";
    }
}
