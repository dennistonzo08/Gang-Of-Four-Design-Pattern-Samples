using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proxy_Design.Interface;

namespace Proxy_Design.Models
{
    public class AWSStorage : IStorage
    {
        string _folderlocation;

        public AWSStorage(string folderlocation)
        {
            _folderlocation = folderlocation;
            OpenFile();
        }

        public void Download(string folderlocation)
        {
            Console.WriteLine($"Downloading file to {folderlocation}...");
        }

        public void Upload(string folderlocation)
        {
            Console.WriteLine($"Uploading file from {folderlocation} to cloud...");
        }

        public void OpenFile()
        {
            Console.WriteLine($"Opening File Location: {_folderlocation}");
        }
    }
}
