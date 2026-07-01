using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace midproject_winform.BL
{
    
        public interface ISearchable
        {
            bool MatchesSearch(string keyword);
        }
    }
