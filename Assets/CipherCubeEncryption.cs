using UnityEngine;
using System.IO;

public class MagicCubeEncryptor : MonoBehaviour
{
    public string inputImagePath = "Assets/InputImage.png"; // 輸入圖片路徑
    public string outputImagePath = "Assets/EncryptedImage.png"; // 輸出圖片路徑
    /*
    public int blockSize = 64; // 區塊大小，可設 32, 64, 128 等

    void Start()
    {
        Texture2D originalTexture = LoadTexture(inputImagePath);
        if (originalTexture == null)
        {
            Debug.LogError("載入圖片失敗！");
            return;
        }

        int width = originalTexture.width;
        int height = originalTexture.height;

        Color32[] pixels = originalTexture.GetPixels32();
        Texture2D encryptedTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);

        int blocksX = width / blockSize;
        int blocksY = height / blockSize;

        for (int by = 0; by < blocksY; by++)
        {
            for (int bx = 0; bx < blocksX; bx++)
            {
                byte[,] R = new byte[blockSize, blockSize];
                byte[,] G = new byte[blockSize, blockSize];
                byte[,] B = new byte[blockSize, blockSize];

                // 擷取每塊區塊像素資料
                for (int y = 0; y < blockSize; y++)
                {
                    for (int x = 0; x < blockSize; x++)
                    {
                        int px = bx * blockSize + x;
                        int py = by * blockSize + y;
                        Color32 pixel = pixels[py * width + px];
                        R[y, x] = pixel.r;
                        G[y, x] = pixel.g;
                        B[y, x] = pixel.b;
                    }
                }

                // Logistic 映射 & 亂序索引
                double[] logisticSeq = GenerateLogisticSequence(0.5, 3.99, blockSize * blockSize, 1000);
                int[] sortedIdx = GetSortedIndices(logisticSeq);

                // 旋轉處理
                byte[,] scrambledR = ScrambleChannel(R, sortedIdx, blockSize, blockSize);
                byte[,] scrambledG = ScrambleChannel(G, sortedIdx, blockSize, blockSize);
                byte[,] scrambledB = ScrambleChannel(B, sortedIdx, blockSize, blockSize);

                PerformRotationBasedOnX(logisticSeq, ref scrambledR, blockSize, blockSize);
                PerformRotationBasedOnX(logisticSeq, ref scrambledG, blockSize, blockSize);
                PerformRotationBasedOnX(logisticSeq, ref scrambledB, blockSize, blockSize);

                // 將結果寫回圖片
                for (int y = 0; y < blockSize; y++)
                {
                    for (int x = 0; x < blockSize; x++)
                    {
                        int px = bx * blockSize + x;
                        int py = by * blockSize + y;
                        encryptedTexture.SetPixel(px, py, new Color32(scrambledR[y, x], scrambledG[y, x], scrambledB[y, x], 255));
                    }
                }
            }
        }

        encryptedTexture.Apply();
        SaveTextureAsPNG(encryptedTexture, outputImagePath);
        Debug.Log("加密後的 NxN 圖像已保存：" + outputImagePath);
    }
    */

    
    void Start()
    {
        // 載入圖片
        Texture2D originalTexture = LoadTexture(inputImagePath);
        if (originalTexture == null)
        {
            Debug.LogError("載入圖片失敗！");
            return;
        }

        // 取得圖片尺寸
        int width = originalTexture.width;
        int height = originalTexture.height;

        // 分離 RGB 通道
        Color32[] pixels = originalTexture.GetPixels32();
        byte[,] R = new byte[height, width];
        byte[,] G = new byte[height, width];
        byte[,] B = new byte[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color32 pixel = pixels[y * width + x];
                R[y, x] = pixel.r;
                G[y, x] = pixel.g;
                B[y, x] = pixel.b;
            }
        }

        byte[,] FlipMatrixVertically(byte[,] matrix, int width, int height)
        {
            byte[,] flippedMatrix = new byte[height, width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    flippedMatrix[height - y - 1, x] = matrix[y, x];
                }
            }
            return flippedMatrix;
        }

        byte[,] RotateMatrix90Degrees(byte[,] matrix, int width, int height)
        {
            byte[,] rotatedMatrix = new byte[height, width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    rotatedMatrix[x, height - y - 1] = matrix[y, x];
                }
            }
            return rotatedMatrix;
        }

        byte[,] RotateMatrix90DegreesCounterClockwise(byte[,] matrix, int width, int height)
        {
            byte[,] rotatedMatrix = new byte[height, width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    rotatedMatrix[width - x - 1, y] = matrix[y, x];
                }
            }
            return rotatedMatrix;
        }




        // 1. 矩陣 B 垂直反轉
        B = FlipMatrixVertically(B, width, height);

        // 2. R 矩陣以 G(0,0) (0,-h) 軸旋轉 pi/2
        byte[,] rotatedR = RotateMatrix90Degrees(R, width, height);

        // 3. B' 以 G(0,-h) (-h,w) 軸旋轉 -pi/2
        byte[,] rotatedB = RotateMatrix90DegreesCounterClockwise(B, width, height);

        // 4. 使用 Logistic 映射進行排序
        int t = 1000; // 迭代次數
        double[] logisticSequence = GenerateLogisticSequence(0.5, 3.99, width * height, t);
        int[] sortedIndices = GetSortedIndices(logisticSequence);

        // 5. 對每個通道進行置亂
        byte[,] scrambledR = ScrambleChannel(rotatedR, sortedIndices, width, height);
        byte[,] scrambledG = ScrambleChannel(G, sortedIndices, width, height);
        byte[,] scrambledB = ScrambleChannel(rotatedB, sortedIndices, width, height);

        // 6. 使用 Logistic 映射排序後的數據進行旋轉操作
        PerformRotationBasedOnX(logisticSequence, ref scrambledR, width, height);
        PerformRotationBasedOnX(logisticSequence, ref scrambledG, width, height);
        PerformRotationBasedOnX(logisticSequence, ref scrambledB, width, height);

        // 7. 擴展寬度至 2w，生成加密圖片
        Texture2D encryptedTexture = new Texture2D(2 * width, height, TextureFormat.RGBA32, false);
        Color32[] encryptedPixels = new Color32[2 * width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                byte r = scrambledR[y, x];
                byte g = scrambledG[y, x];
                byte b = scrambledB[y, x];
                encryptedPixels[y * 2 * width + x] = new Color32(r, g, b, 255);

                // 把同樣的像素放置到寬度擴展的部分
                encryptedPixels[y * 2 * width + x + width] = new Color32(r, g, b, 255);
            }
        }

        encryptedTexture.SetPixels32(encryptedPixels);
        encryptedTexture.Apply();

        // 8. 保存加密後的圖片
        SaveTextureAsPNG(encryptedTexture, outputImagePath);
        Debug.Log("加密後的圖片已保存至：" + outputImagePath);
    }
    

    Texture2D LoadTexture(string path)
    {
        if (File.Exists(path))
        {
            byte[] fileData = File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(fileData);
            return tex;
        }
        return null;
    }

    void SaveTextureAsPNG(Texture2D texture, string path)
    {
        byte[] bytes = texture.EncodeToPNG();
        File.WriteAllBytes(path, bytes);
    }

    double[] GenerateLogisticSequence(double x0, double r, int size, int iterations)
    {
        double[] sequence = new double[size];
        double x = x0;
        for (int i = 0; i < iterations; i++)
        {
            x = r * x * (1 - x);
        }
        for (int i = 0; i < size; i++)
        {
            x = r * x * (1 - x);
            sequence[i] = x;
        }
        return sequence;
    }

    int[] GetSortedIndices(double[] sequence)
    {
        int length = sequence.Length;
        int[] indices = new int[length];
        for (int i = 0; i < length; i++)
        {
            indices[i] = i;
        }
        System.Array.Sort(sequence, indices);
        return indices;
    }

    byte[,] ScrambleChannel(byte[,] channel, int[] indices, int width, int height)
    {
        byte[] flatChannel = new byte[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                flatChannel[y * width + x] = channel[y, x];
            }
        }

        byte[] scrambledFlat = new byte[width * height];
        for (int i = 0; i < indices.Length; i++)
        {
            scrambledFlat[i] = flatChannel[indices[i]];
        }

        byte[,] scrambledChannel = new byte[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                scrambledChannel[y, x] = scrambledFlat[y * width + x];
            }
        }

        return scrambledChannel;
    }

    // 依據 X^ 值進行旋轉操作
    void PerformRotationBasedOnX(double[] X, ref byte[,] matrix, int width, int height)
    {
        for (int i = 0; i < X.Length; i++)
        {
            if (X[i] >= 2)
            {
                // 縱軸旋轉
                matrix = RotateMatrixVertically(matrix, width, height);
            }
            else
            {
                // 橫軸旋轉
                matrix = RotateMatrixHorizontally(matrix, width, height);
            }
        }
    }

    // 水平旋轉
    byte[,] RotateMatrixHorizontally(byte[,] matrix, int width, int height)
    {
        byte[,] rotatedMatrix = new byte[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                rotatedMatrix[y, width - x - 1] = matrix[y, x];
            }
        }
        return rotatedMatrix;
    }

    byte[,] RotateMatrixVertically(byte[,] matrix, int width, int height)
    {
        byte[,] flippedMatrix = new byte[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                flippedMatrix[height - y - 1, x] = matrix[y, x];
            }
        }
        return flippedMatrix;
    }
}
