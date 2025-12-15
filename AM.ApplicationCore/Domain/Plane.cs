using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace AM.ApplicationCore.Domain
{
    public class Plane
    {
        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }
        public DateTime ManufactureDate { get; set; }
        public int PlaneId { get; set; }
        public PlaneType PlaneType { get; set; }
        public virtual ICollection<Flight?>? Flights { get; set; }

        public override string ToString()
        {
            return $"Plane {PlaneId}, Type: {PlaneType}, Capacity: {Capacity}, Manufactured on: {ManufactureDate.ToShortDateString()}";
        }
    }
}
