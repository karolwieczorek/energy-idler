"""Serve a Unity WebGL build folder for local testing.

Unlike `python -m http.server`, this sends pre-compressed `.br` / `.gz` files with a
Content-Encoding header and the MIME type of the file inside, so the browser decompresses
them. Without that a Brotli or gzip build fails to load with "Invalid or unexpected token".

Usage: python serve-webgl.py [directory] [--port 8080]
"""
import argparse
import functools
import http.server
from urllib.parse import urlparse

ENCODINGS = {".br": "br", ".gz": "gzip"}
TYPES = {".wasm": "application/wasm", ".js": "application/javascript", ".data": "application/octet-stream"}


class Handler(http.server.SimpleHTTPRequestHandler):
    status = None

    def send_response(self, code, message=None):
        self.status = code
        super().send_response(code, message)

    def guess_type(self, path):
        inner, encoding = split_encoding(str(path))
        if encoding:
            for extension, mime in TYPES.items():
                if inner.endswith(extension):
                    return mime
        return super().guess_type(path)

    def send_head(self):
        # Never answer 304. A copy cached from a server that sent no Content-Encoding stays
        # broken as long as it is revalidated, both in the browser and in Unity's own cache.
        del self.headers["If-Modified-Since"]
        return super().send_head()

    def end_headers(self):
        _, encoding = split_encoding(urlparse(self.path).path)
        # Only for the file itself: an error page for a missing .br file is plain HTML.
        if encoding and self.status == 200:
            self.send_header("Content-Encoding", encoding)
        # A rebuilt build must never be mixed with files cached from the previous one.
        self.send_header("Cache-Control", "no-store")
        super().end_headers()


def split_encoding(path):
    for suffix, encoding in ENCODINGS.items():
        if path.endswith(suffix):
            return path[: -len(suffix)], encoding
    return path, None


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("directory", nargs="?", default=".", help="build folder containing index.html")
    parser.add_argument("--port", type=int, default=8080)
    args = parser.parse_args()

    handler = functools.partial(Handler, directory=args.directory)
    # Loopback only: the build is opened from this machine, and it avoids a firewall prompt.
    with http.server.ThreadingHTTPServer(("127.0.0.1", args.port), handler) as server:
        print(f"Serving {args.directory} at http://localhost:{args.port}", flush=True)
        server.serve_forever()


if __name__ == "__main__":
    main()
