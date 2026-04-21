using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
namespace BooksProject.Code
{
    public class FilesHelper
    {
        private readonly IWebHostEnvironment webHost;

        public FilesHelper(IWebHostEnvironment webHost)
        {
            this.webHost = webHost;
        }
      

        public string UploadFile(IFormFile file, string Folder)
        {
            if (file != null)
            {
                var filedir = Path.Combine(webHost.WebRootPath, Folder);
                var fileName = Guid.NewGuid() + "-" + file.FileName;
                var filepath = Path.Combine(filedir, fileName);

                using(FileStream fileStream = new FileStream(filepath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                    return fileName;
                }

               

            }
            else
            {
                return string.Empty;
            }


        }
    }
}
