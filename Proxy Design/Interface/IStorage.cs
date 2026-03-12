using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proxy_Design.Interface
{
    public interface IStorage
    {
        void Upload(string folderlocation);

        void Download(string folderlocation);
    }
}
