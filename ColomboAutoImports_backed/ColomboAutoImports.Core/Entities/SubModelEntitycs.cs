namespace ColomboAutoImports.Core.Entities
{
    public class SubModelEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int ModelId { get; set; }
        public virtual ModelEntity Model { get; set; }

        public virtual ICollection<VehicleEntity> Vehicles { get; set; }
    }

}
