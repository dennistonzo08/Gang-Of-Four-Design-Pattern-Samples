using Proxy_Design.Interface;
using Proxy_Design.Proxy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proxy_Design
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string folderlocation = @"C:\User\Downloads\photo.jpg";
            IStorage storage1 = new ProxyAWSStorage(folderlocation);

            storage1.Download(folderlocation);
            storage1.Upload(folderlocation);
        }
    }
}
