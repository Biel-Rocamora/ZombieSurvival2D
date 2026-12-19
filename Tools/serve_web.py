"""Serve the generated browser build locally: python Tools/serve_web.py"""
from http.server import ThreadingHTTPServer, SimpleHTTPRequestHandler
from pathlib import Path
from functools import partial

root = Path(__file__).resolve().parents[1] / "Builds" / "ZombieSurvival2D-Web"
if not root.is_dir():
    raise SystemExit("Generate the Web build from Unity first.")
class WebHandler(SimpleHTTPRequestHandler):
    def do_GET(self):
        if self.path == "/__health":
            body = ('{"ready":' + str((root / "index.html").exists()).lower() + '}').encode()
            self.send_response(200)
            self.send_header("Content-Type", "application/json")
            self.send_header("Content-Length", str(len(body)))
            self.end_headers()
            self.wfile.write(body)
            return
        return super().do_GET()

SimpleHTTPRequestHandler.extensions_map.update({".wasm": "application/wasm", ".js": "application/javascript"})
def create_server(port=8086):
    return ThreadingHTTPServer(("127.0.0.1", port), partial(WebHandler, directory=str(root)))

if __name__ == "__main__":
    print("Open http://127.0.0.1:8086/", flush=True)
    with create_server() as server:
        server.serve_forever()
