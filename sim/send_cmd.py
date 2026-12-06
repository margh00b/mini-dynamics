import socket
import sys

cab_id, angle = sys.argv[1], sys.argv[2]
with socket.create_connection(("127.0.0.1", 9200), timeout=2) as s:
    s.sendall(f"SET {cab_id} {angle}\n".encode())
    print(s.makefile().readline().strip())
