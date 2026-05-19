# .Lunpark format

`.Lunpark` files are encrypted binary files exported by the language-pack GUI tool.

The SDK is required to read them. A plain text editor should not show the translation JSON directly.

File container:

```text
LUNPARK       7-byte magic header
version       1 byte, currently 1
cipher        1 byte, currently 1 for the simple XOR cipher
length        4-byte little-endian encrypted payload length
payload       encrypted UTF-8 JSON bytes
```

The current cipher is intentionally simple: it hides the JSON from casual reading, but it is not strong security.

The encrypted payload contains UTF-8 JSON with this shape:

Minimum payload:

```json
{
  "format": "Lunpark",
  "version": 1,
  "locales": {
    "ko_kr": {
      "3234": "안녕하세요"
    }
  }
}
```

The runtime also accepts object values with a `text` field:

```json
{
  "locales": {
    "ko_kr": {
      "3234": { "text": "안녕하세요" }
    }
  }
}
```

Token shape:

```text
lun:<slot|ltn>:<locale>:<textId>
```

- `slot`: the number returned by `Lunpark.Lood(...)` or `Lunpark.Load(...)`.
- `ltn`: the default loaded file, used when you do not want to track a slot number.
- `locale`: a translation/image pack key such as `ko_kr`.
- `textId`: the numeric text id, such as `3234`.
