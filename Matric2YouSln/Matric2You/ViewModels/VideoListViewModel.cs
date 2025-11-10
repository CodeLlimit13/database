using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Matric2You.Models;
using Matric2You.Services;

namespace Matric2You.ViewModels
{
    public class VideoListViewModel : INotifyPropertyChanged
    {
        private readonly VideoService _videoService;
        private bool _isLoading;
        private string _searchText = string.Empty;
        private Videos? _selectedVideo;

        public VideoListViewModel(VideoService videoService)
        {
            _videoService = videoService;
            Videos = new ObservableCollection<Videos>();

            LoadVideosCommand = new Command(async () => await LoadVideos());
            SearchCommand = new Command(async () => await SearchVideos());
            RefreshCommand = new Command(async () => await RefreshVideos());
        }

        public ObservableCollection<Videos> Videos { get; set; }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public Videos? SelectedVideo
        {
            get => _selectedVideo;
            set
            {
                _selectedVideo = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadVideosCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }

        public async Task LoadVideos()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                Videos.Clear();

                var videos = await _videoService.GetAllVideos();

                foreach (var video in videos)
                {
                    Videos.Add(video);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading videos: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadVideosByLesson(int lessonId)
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                Videos.Clear();

                var videos = await _videoService.GetVideosByLesson(lessonId);

                foreach (var video in videos)
                {
                    Videos.Add(video);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading videos: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadVideosByTopic(int topicId)
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                Videos.Clear();

                var videos = await _videoService.GetVideosByTopic(topicId);

                foreach (var video in videos)
                {
                    Videos.Add(video);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading videos: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadVideosBySubject(int subjectId)
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                Videos.Clear();

                var videos = await _videoService.GetVideosBySubject(subjectId);

                foreach (var video in videos)
                {
                    Videos.Add(video);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading videos: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task SearchVideos()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await LoadVideos();
                return;
            }

            try
            {
                IsLoading = true;
                Videos.Clear();

                var videos = await _videoService.SearchVideos(SearchText);

                foreach (var video in videos)
                {
                    Videos.Add(video);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error searching videos: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task RefreshVideos()
        {
            await LoadVideos();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}