FROM python:3.12-slim
WORKDIR /app
COPY requirements-security.txt .
RUN pip install --no-cache-dir -r requirements-security.txt
COPY security ./security
COPY nmap ./nmap
COPY send_findings.py .
CMD ["python", "send_findings.py", "nmap/windows_vm.xml", "DEV001"]
