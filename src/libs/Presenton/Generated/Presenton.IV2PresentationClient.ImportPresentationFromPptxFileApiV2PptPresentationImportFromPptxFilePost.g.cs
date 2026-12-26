#nullable enable

namespace Presenton
{
    public partial interface IV2PresentationClient
    {
        /// <summary>
        /// Import Presentation From Pptx File
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Guid> ImportPresentationFromPptxFileApiV2PptPresentationImportFromPptxFilePostAsync(

            global::Presenton.BodyImportPresentationFromPptxFileApiV2PptPresentationImportFromPptxFilePost request,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import Presentation From Pptx File
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Presenton.AutoSDKHttpResponse<global::System.Guid>> ImportPresentationFromPptxFileApiV2PptPresentationImportFromPptxFilePostAsResponseAsync(

            global::Presenton.BodyImportPresentationFromPptxFileApiV2PptPresentationImportFromPptxFilePost request,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import Presentation From Pptx File
        /// </summary>
        /// <param name="pptxFile">
        /// PPTX file to import
        /// </param>
        /// <param name="pptxFilename">
        /// PPTX file to import
        /// </param>
        /// <param name="fontFiles">
        /// Font files to upload
        /// </param>
        /// <param name="originalFontNames">
        /// Original font names to replace (same order as font_files)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::System.Guid> ImportPresentationFromPptxFileApiV2PptPresentationImportFromPptxFilePostAsync(
            byte[] pptxFile,
            string pptxFilename,
            global::System.Collections.Generic.IList<byte[]>? fontFiles = default,
            global::System.Collections.Generic.IList<string>? originalFontNames = default,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Import Presentation From Pptx File
        /// </summary>
        /// <param name="pptxFile">
        /// PPTX file to import
        /// </param>
        /// <param name="pptxFilename">
        /// PPTX file to import
        /// </param>
        /// <param name="fontFiles">
        /// Font files to upload
        /// </param>
        /// <param name="originalFontNames">
        /// Original font names to replace (same order as font_files)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Guid> ImportPresentationFromPptxFileApiV2PptPresentationImportFromPptxFilePostAsync(
            global::System.IO.Stream pptxFile,
            string pptxFilename,
            global::System.Collections.Generic.IList<byte[]>? fontFiles = default,
            global::System.Collections.Generic.IList<string>? originalFontNames = default,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import Presentation From Pptx File
        /// </summary>
        /// <param name="pptxFile">
        /// PPTX file to import
        /// </param>
        /// <param name="pptxFilename">
        /// PPTX file to import
        /// </param>
        /// <param name="fontFiles">
        /// Font files to upload
        /// </param>
        /// <param name="originalFontNames">
        /// Original font names to replace (same order as font_files)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Presenton.AutoSDKHttpResponse<global::System.Guid>> ImportPresentationFromPptxFileApiV2PptPresentationImportFromPptxFilePostAsResponseAsync(
            global::System.IO.Stream pptxFile,
            string pptxFilename,
            global::System.Collections.Generic.IList<byte[]>? fontFiles = default,
            global::System.Collections.Generic.IList<string>? originalFontNames = default,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Import Presentation From Pptx File
        /// </summary>
        /// <param name="pptxFile">
        /// The memory to send as the multipart 'pptx_file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="pptxFilename">
        /// PPTX file to import
        /// </param>
        /// <param name="fontFiles">
        /// Font files to upload
        /// </param>
        /// <param name="originalFontNames">
        /// Original font names to replace (same order as font_files)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Guid> ImportPresentationFromPptxFileApiV2PptPresentationImportFromPptxFilePostAsync(
            global::System.ReadOnlyMemory<byte> pptxFile,
            string pptxFilename,
            global::System.Collections.Generic.IList<byte[]>? fontFiles = default,
            global::System.Collections.Generic.IList<string>? originalFontNames = default,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import Presentation From Pptx File
        /// </summary>
        /// <param name="pptxFile">
        /// The sequence to send as the multipart 'pptx_file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="pptxFilename">
        /// PPTX file to import
        /// </param>
        /// <param name="fontFiles">
        /// Font files to upload
        /// </param>
        /// <param name="originalFontNames">
        /// Original font names to replace (same order as font_files)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Guid> ImportPresentationFromPptxFileApiV2PptPresentationImportFromPptxFilePostAsync(
            global::System.Buffers.ReadOnlySequence<byte> pptxFile,
            string pptxFilename,
            global::System.Collections.Generic.IList<byte[]>? fontFiles = default,
            global::System.Collections.Generic.IList<string>? originalFontNames = default,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}