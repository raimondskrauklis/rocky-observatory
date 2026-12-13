#!/usr/bin/env python3
"""Serve a Unity WebGL Brotli build on 127.0.0.1 only (local testing, not production).

Usage: python3 apps/game-unity/tools/serve_webgl.py apps/game-unity/Build/WebGL [port]
"""
import functools
import http.server
import sys

TYPES = {".wasm": "application/wasm", ".js": "application/javascript", ".data": "application/octet-stream"}


class Handler(http.server.SimpleHTTPRequestHandler):
    def guess_type(self, path):
        path = path.split("?", 1)[0].split("#", 1)[0]  # same rule as end_headers
        if path.endswith(".br"):
            path = path[:-3]
        for ext, ctype in TYPES.items():
            if path.endswith(ext):
                return ctype
        return super().guess_type(path)

    def list_directory(self, path):
        # No directory listings: serve the build's files only.
        self.send_error(404, "Not found")
        return None

    status = 0

    def send_response(self, code, message=None):
        self.status = code
        super().send_response(code, message)

    def end_headers(self):
        # Only a served .br file is Brotli; a 404/403 body is plain text.
        if self.status == 200 and self.path.split("?", 1)[0].split("#", 1)[0].endswith(".br"):
            self.send_header("Content-Encoding", "br")
        self.send_header("Cache-Control", "no-store")
        super().end_headers()


class Server(http.server.ThreadingHTTPServer):
    # Explicit: a quick stop/restart must not fail on a port left in TIME_WAIT.
    allow_reuse_address = True
    daemon_threads = True


def main():
    root = sys.argv[1] if len(sys.argv) > 1 else "."
    port = int(sys.argv[2]) if len(sys.argv) > 2 else 8765
    handler = functools.partial(Handler, directory=root)
    with Server(("127.0.0.1", port), handler) as httpd:
        print(f"Serving {root} at http://127.0.0.1:{port}/")
        httpd.serve_forever()


if __name__ == "__main__":
    main()
