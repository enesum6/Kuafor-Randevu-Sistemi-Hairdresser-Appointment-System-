using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ortak_Paylasilan
{
    public partial class Randevular
    {
        public int RandevuID { get; set; }
        public DateTime Tarih { get; set; }

        public int MusteriID { get; set; }
        public int HizmetID { get; set; }

        [ForeignKey("MusteriID")]
        public virtual Musteriler? Musteri { get; set; }

        // EKSİK OLAN VE HATAYA SEBEP OLAN SATIR BURASI:
        [ForeignKey("HizmetID")]
        public virtual Hizmetler? Hizmet { get; set; }
    }
}



