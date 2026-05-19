using Lunpacker;

Lunpark.Clear();

var json = """
{
  "format": "Lunpark",
  "version": 1,
  "locales": {
    "ko_kr": {
      "3234": "시작",
      "9000": { "text": "설정" }
    },
    "en_us": {
      "3234": "Start"
    }
  }
}
""";

var encrypted = Lunpark.PackJson(json);
AssertNotEqual((byte)'{', encrypted[0], "encrypted file is not plain JSON");

var slot = Lunpark.PakLoodUtf8(encrypted);
AssertEqual(1, slot, "first slot");
AssertEqual("시작", Lun.T("lun:1:ko_kr:3234"), "numeric slot token");
AssertEqual("Start", Lun.T("lun:ltn:en_us:3234"), "default ltn token");
AssertEqual("설정", "lun:ltn:ko_kr:9000".Lun(), "extension token");
AssertEqual("plain text", Lun.T("plain text"), "plain string passthrough");

Console.WriteLine("All Lunpacker tests passed.");

static void AssertEqual<T>(T expected, T actual, string name)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException(name + " failed. Expected '" + expected + "', got '" + actual + "'.");
    }
}

static void AssertNotEqual<T>(T unexpected, T actual, string name)
{
    if (EqualityComparer<T>.Default.Equals(unexpected, actual))
    {
        throw new InvalidOperationException(name + " failed. Unexpected value '" + unexpected + "'.");
    }
}
