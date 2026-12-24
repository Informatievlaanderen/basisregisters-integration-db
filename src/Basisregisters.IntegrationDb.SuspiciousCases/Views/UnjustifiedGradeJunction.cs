namespace Basisregisters.IntegrationDb.SuspiciousCases.Views
{
    using Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UnjustifiedGradeJunction : SuspiciousCase
    {
        public int GradeJunctionPersistentLocalId { get; set; }

        public override Category Category => Category.GradeJunction;
    }

    public sealed class UnjustifiedGradeJunctionConfiguration : IEntityTypeConfiguration<UnjustifiedGradeJunction>
    {
        public void Configure(EntityTypeBuilder<UnjustifiedGradeJunction> builder)
        {
            builder
                .ToView(ViewName, Schema.SuspiciousCases)
                .HasNoKey()
                .ToSqlQuery(@$"
                            SELECT
                                persistent_local_id,
                                grade_junction_persistent_local_id,
                                nis_code,
                                CONCAT('GelijkgrondseKruising-', grade_junction_persistent_local_id) as description
                            FROM {Schema.SuspiciousCases}.{ViewName}");

            builder.Property(x => x.PersistentLocalId).HasColumnName("persistent_local_id");
            builder.Property(x => x.GradeJunctionPersistentLocalId).HasColumnName("grade_junction_persistent_local_id");
            builder.Property(x => x.NisCode).HasColumnName("nis_code");
            builder.Property(x => x.Description).HasColumnName("description");
        }

        public const string ViewName = "view_unjustified_grade_junction";

        // Which junctions are unjustified is decided by the road registry, which keeps a row for each of them. The
        // municipality is the one that maintains one of the two road segments that cross.
        public const string Create = $@"
            DROP VIEW IF EXISTS {Schema.SuspiciousCases}.{ViewName};
            CREATE VIEW {Schema.SuspiciousCases}.{ViewName} AS
            SELECT DISTINCT
                CAST(gj.grade_junction_id as varchar) AS persistent_local_id,
                gj.grade_junction_id AS grade_junction_persistent_local_id,
                muni.nis_code AS nis_code
            FROM {SchemaLatestItems.UnjustifiedGradeJunctions} gj
            JOIN {SchemaLatestItems.RoadSegmentV2} rs on
                rs.id in (gj.road_segment_id_1, gj.road_segment_id_2)
                and rs.is_removed = false
            CROSS JOIN LATERAL jsonb_array_elements(rs.attributes -> 'maintenanceAuthorityId') as maintainer
            JOIN {SchemaLatestItems.Municipality} as muni on
                CAST(muni.nis_code as varchar) = maintainer ->> 'value'
                and muni.is_removed = false
            ;";
    }
}
