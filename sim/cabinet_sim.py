import random
import socket
import sys
import threading
import time

TELEMETRY_ADDR = ("127.0.0.1", 9100)
CONTROL_PORT = 9200
SEND_INTERVAL = 0.1
DROP_RATE = 0.02


class Cabinet:
    def __init__(self, cab_id):
        self.id = cab_id
        self.angle = 0.0
        self.temp = 40.0
        self.seq = 0
        self.lock = threading.Lock()


cabinets = {f"cab{i}": Cabinet(f"cab{i}") for i in (1, 2, 3)}


def telemetry_loop():
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    while True:
        for cab in cabinets.values():
            with cab.lock:
                cab.seq += 1
                cab.temp += random.uniform(-0.2, 0.2)
                msg = f"T|{cab.id}|{cab.angle:.1f}|{cab.temp:.1f}|{cab.seq}"
            if random.random() > DROP_RATE:
                sock.sendto(msg.encode(), TELEMETRY_ADDR)
        time.sleep(SEND_INTERVAL)


def handle_command(line):
    parts = line.strip().split()
    if len(parts) != 3 or parts[0] != "SET":
        return "ERR bad_command"
    _, cab_id, angle_text = parts
    cab = cabinets.get(cab_id)
    if cab is None:
        return "ERR unknown_id"
    try:
        angle = float(angle_text)
    except ValueError:
        return "ERR bad_angle"
    in_range = 0.0 <= angle <= 10.0
    on_step = abs(angle * 10 - round(angle * 10)) < 1e-6
    if not (in_range and on_step):
        return "ERR bad_angle"

    with cab.lock:
        cab.angle = round(angle, 1)
    return "OK"


def handle_client(conn):
    with conn:
        stream = conn.makefile("rw", newline="\n")
        for line in stream:
            stream.write(handle_command(line) + "\n")
            stream.flush()


def serve_control():
    server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    if sys.platform == "win32":
        server.setsockopt(socket.SOL_SOCKET, socket.SO_EXCLUSIVEADDRUSE, 1)
    else:
        server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    server.bind(("127.0.0.1", CONTROL_PORT))
    server.listen()
    print(f"Simulator running. TCP control on {CONTROL_PORT}, UDP telemetry to 9100.")
    while True:
        conn, _ = server.accept()
        threading.Thread(target=handle_client, args=(conn,), daemon=True).start()


if __name__ == "__main__":
    threading.Thread(target=telemetry_loop, daemon=True).start()
    serve_control()
