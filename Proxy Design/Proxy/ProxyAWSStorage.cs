using Proxy_Design.Interface;
using Proxy_Design.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proxy_Design.Proxy
{
    public class ProxyAWSStorage : IStorage
    {
        AWSStorage _awsstorage;
        string _folderlocation;

        public ProxyAWSStorage(string folderlocation)
        {
            _folderlocation = folderlocation;
        }

        public void Download(string folderlocation)
        {
            if (_awsstorage == null)
            {
                _awsstorage = new AWSStorage(folderlocation);
            }

            _awsstorage.Download(folderlocation);
        }

        public void Upload(string folderlocation)
        {
            if (_awsstorage == null)
            {
                _awsstorage = new AWSStorage(folderlocation);
            }

            _awsstorage.Upload(folderlocation);
        }

        public void OpenFile()
        {
            if (_awsstorage == null)
            {
                _awsstorage = new AWSStorage(_folderlocation);
            }

            _awsstorage.OpenFile();
        }
    }
}
