using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace techDemo.Model
{
    public partial class Товары
    {

        public string ПутьФото => string.IsNullOrEmpty(Фото) ? "/Assets/picture.png" : $"/Assets/{Фото}";


        public Nullable<short> ЦенаСоСкидкой{
            get
            {
                if(!Цена.HasValue || !Действующая_скидка.HasValue || Действующая_скидка.Value <= 0)
                {
                    return null;
                }
                return (short?)(Цена.Value - (Цена.Value * Действующая_скидка.Value / 100));
            }
        }

        public bool ЕстьСкидка => ЦенаСоСкидкой.HasValue;
        public bool СкидкаБольше15 => Действующая_скидка.HasValue && Действующая_скидка.Value >= 15;

        public bool НетНаСкладе => Кол_во_на_складе.HasValue && Кол_во_на_складе.Value <= 0;
    }
    
}
