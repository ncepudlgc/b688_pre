# Development environment for Godot C# project
FROM mcr.microsoft.com/dotnet/sdk:8.0

# Install dependencies
RUN apt-get update && \
    apt-get install -y \
        wget \
        unzip \
        curl \
        git \
        nano \
        vim \
        && rm -rf /var/lib/apt/lists/*

# Install Godot (headless for CI/development)
RUN wget -q https://github.com/godotengine/godot/releases/download/4.4.1-stable/Godot_v4.4.1-stable_linux.x86_64.zip && \
    unzip Godot_v4.4.1-stable_linux.x86_64.zip && \
    mv Godot_v4.4.1-stable_linux.x86_64 /usr/local/bin/godot && \
    chmod +x /usr/local/bin/godot && \
    rm Godot_v4.4.1-stable_linux.x86_64.zip

# Set working directory
WORKDIR /workspace

# Copy project files
COPY . .

# Default to bash shell for development
CMD ["/bin/bash"]