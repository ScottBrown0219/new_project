using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Basler.Pylon;

namespace BaslerCameraApp.Services
{
    public class BaslerCameraService : IDisposable
    {
        private Camera camera;

        public BaslerCameraService()
        {
            camera = new Camera();
        }

        public byte[] CaptureImage()
        {
#if WINDOWS
            try
            {
                camera.Open();
                using (IGrabResult grabResult = camera.StreamGrabber.GrabOne(5000))
                {
                    if (grabResult.GrabSucceeded)
                    {
                        using (Bitmap bitmap = new Bitmap(grabResult.Width, grabResult.Height, PixelFormat.Format32bppRgb))
                        {
                            BitmapData bmpData = bitmap.LockBits(
                                new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                                ImageLockMode.WriteOnly, bitmap.PixelFormat);

                            // Copy the image data from the camera to the bitmap
                            System.Runtime.InteropServices.Marshal.Copy(grabResult.PixelData as byte[], 0, bmpData.Scan0, (int)grabResult.PayloadSize);
                            bitmap.UnlockBits(bmpData);

                            // Convert bitmap to byte array
                            using (MemoryStream ms = new MemoryStream())
                            {
                                bitmap.Save(ms, ImageFormat.Jpeg);
                                return ms.ToArray();
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Failed to grab image.");
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error capturing image: {ex.Message}");
                return null;
            }
            finally
            {
                camera.Close();
            }
#else
            throw new PlatformNotSupportedException("CaptureImage is only supported on Windows.");
#endif
        }

        // Dispose and release camera resources
        public void Dispose()
        {
            if (camera != null)
            {
                camera.Close();
                camera.Dispose();
                Console.WriteLine("Camera resources released.");
            }
        }
    }
}
