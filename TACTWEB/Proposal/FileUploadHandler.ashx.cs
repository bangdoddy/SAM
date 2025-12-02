using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using DefaultClass;
using EntitiesClass;
using Org.BouncyCastle.Asn1.Ocsp;

namespace TACT.WEB.Proposal
{
    /// <summary>
    /// Summary description for FileUploadHandler
    /// </summary>
    public class FileUploadHandler : IHttpHandler {
        Global gb = new Global();
        GlobalEntities ge = new GlobalEntities();

        public void ProcessRequest (HttpContext context) {
           
            // Check if this is a file upload request
            if (context.Request.Files.Count > 0)
            {
                try
                {
                    // Get the uploaded file
                    HttpPostedFile uploadedFile = context.Request.Files[0];
                    // Check if the file has content
                    if (uploadedFile.ContentLength > 0)
                    {
                        // Create a safe filename
                        string fileName = Path.GetFileName(uploadedFile.FileName);
                        string safeFileName = Guid.NewGuid().ToString() + Path.GetExtension(fileName);
                        // Define the upload path
                        string uploadPath = context.Server.MapPath("~/Files/Proposal/");
                        // Create directory if it doesn't exist
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }
                        // Save the file
                        // string filePath = Path.Combine(uploadPath, safeFileName);
                        string filePath = Path.Combine(uploadPath, fileName);
                        uploadedFile.SaveAs(filePath);
                        // Return success response
                        context.Response.ContentType = "text/plain";
                        context.Response.Write("File uploaded successfully: " + fileName);
                    }
                    else
                    {
                        context.Response.ContentType = "text/plain";
                        context.Response.Write("Empty file");
                        context.Response.StatusCode = 400;
                    }
                }
                catch (Exception ex)
                {
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Error: " + ex.Message);
                    context.Response.StatusCode = 500;
                }
            }
            else
            {
                context.Response.ContentType = "text/plain";
                context.Response.Write("No files to upload");
                context.Response.StatusCode = 400;
            }
        }

            public bool IsReusable {
            get {
                return false;
            }
        }
    }
}