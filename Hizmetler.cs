using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ortak_Paylasilan
{
    public partial class Hizmetler
    {
        public int HizmetID { get; set; }
        public string HizmetAdi { get; set; }
        public int Sure { get; set;}
        public int Ucret {  get; set;}
        //public ICollection<Randevular> Randevular { get; set; }=new List<Randevular>();
    }
}
