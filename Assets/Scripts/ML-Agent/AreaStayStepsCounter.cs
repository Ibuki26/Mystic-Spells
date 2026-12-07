using System;
using UnityEngine;
using System.IO;
using System.Text;

//エージェントのエリア滞在ステップ数を計測するクラス
public class AreaStayStepsCounter : MonoBehaviour
{
    [SerializeField] private bool logOn;
    [SerializeField] private CameraArea[] _cameraAreas;
    [SerializeField] private CameraController _controller;

    private int[] _areaStaySteps;
    private string _filePath;

    private void Awake()
    {
        _areaStaySteps = new int[_cameraAreas.Length];

        // CSVファイルの保存先
        _filePath = @"C:\Mine\Game\MysticSpells\AreaStepsCounter.csv";

        // 保存先のフォルダを取得
        string directory = Path.GetDirectoryName(_filePath);

        // フォルダが存在しない場合は作成
        Directory.CreateDirectory(directory);
    }

    // 現在いるエリアの滞在ステップ数を加算
    public void CountAreaStayStep()
    {
        int areaIndex = Array.IndexOf(_cameraAreas, _controller.CurrentArea);

        if (areaIndex < 0 || areaIndex >= _areaStaySteps.Length)
            return;

        _areaStaySteps[areaIndex]++;
    }

    // エリアごとの滞在ステップ数を取得
    public int GetAreaStaySteps(int areaIndex)
    {
        if (areaIndex < 0 || areaIndex >= _areaStaySteps.Length)
            return 0;

        return _areaStaySteps[areaIndex];
    }

    public void ResetStats()
    {
        Array.Clear(_areaStaySteps, 0, _areaStaySteps.Length);
    }

    // CSVファイルにエリアごとの滞在ステップ数を記録する
    public void SaveStatsToCsv()
    {
        if (!logOn) return;

        bool fileExists = File.Exists(_filePath);

        using (StreamWriter writer = new StreamWriter(
            _filePath,
            true,
            new UTF8Encoding(true)))
        {
            // ファイルが存在しない場合は項目名を記録
            if (!fileExists)
            {
                string header = "";

                foreach (CameraArea area in _cameraAreas)
                {
                    if (header != "")
                        header += ",";

                    header += area.name;
                }

                writer.WriteLine(header);
            }

            // 各エリアの滞在ステップ数を記録
            writer.WriteLine(string.Join(",", _areaStaySteps));
        }
    }
}
